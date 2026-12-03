
using EduTrack.CodeFirst.API.Data;
using EduTrack.CodeFirst.API.DTOs.Courses;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduTrack.CodeFirst.API.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Reusable DTO projection

        private static readonly Expression<Func<Course, CourseDto>>
            Projection = c => new CourseDto
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                Description = c.Description,
                CategoryId = c.CategoryId,
                CategoryName = c.Category.CategoryName,
                CreatedBy = c.CreatedBy,
                CreatorName = c.Creator.Name,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                ResourceCount = c.Resources.Count
            };

        // =====================================
        // 1. GET ALL COURSES
        // =====================================

        public async Task<List<CourseDto>> GetAllAsync(
            string? search,
            int? categoryId)
        {
            var query = _context.Courses
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(c =>
                    c.CourseName.Contains(search) ||
                    c.Description.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(c =>
                    c.CategoryId == categoryId.Value);
            }

            return await query
                .OrderByDescending(c => c.CourseId)
                .Select(Projection)
                .ToListAsync();
        }

        // =====================================
        // 2. GET COURSE BY ID
        // =====================================

        public async Task<CourseDto?> GetByIdAsync(
            int courseId)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.CourseId == courseId)
                .Select(Projection)
                .FirstOrDefaultAsync();
        }

        // =====================================
        // 3. GET TRACKED ENTITY
        // =====================================

        public async Task<Course?> GetTrackedAsync(
            int courseId)
        {
            return await _context.Courses
                .FindAsync(courseId);
        }

        // =====================================
        // 4. CHECK COURSE EXISTS
        // =====================================

        public async Task<bool> ExistsAsync(int courseId)
        {
            return await _context.Courses
                .AnyAsync(c => c.CourseId == courseId);
        }

        // =====================================
        // 5. CREATE COURSE
        // =====================================

        public async Task<int> CreateAsync(Course course)
        {
            await _context.Courses.AddAsync(course);

            await _context.SaveChangesAsync();

            return course.CourseId;
        }

        // =====================================
        // 6. UPDATE COURSE
        // =====================================

        public async Task UpdateAsync(Course course)
        {
            // The entity is already tracked by EF Core.
            await _context.SaveChangesAsync();
        }

        // =====================================
        // 7. DELETE COURSE
        // =====================================

        public async Task DeleteAsync(Course course)
        {
            _context.Courses.Remove(course);

            await _context.SaveChangesAsync();
        }
    }
}
