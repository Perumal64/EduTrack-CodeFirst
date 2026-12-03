
using EduTrack.CodeFirst.API.Constants;
using EduTrack.CodeFirst.API.Data;
using EduTrack.CodeFirst.API.DTOs.Dashboard;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EduTrack.CodeFirst.API.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ApplicationDbContext _context;

        public DashboardRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetStatisticsAsync(
            bool isTeacher)
        {
            var dashboard = new DashboardDto
            {
                TotalCourses =
                    await _context.Courses.CountAsync(),

                TotalResources =
                    await _context.Resources.CountAsync(),

                TotalCategories =
                    await _context.Categories.CountAsync(),

                CoursesByCategory =
                    await _context.Categories
                        .AsNoTracking()
                        .OrderBy(c => c.CategoryName)
                        .Select(c => new CategoryCountDto
                        {
                            CategoryId = c.CategoryId,

                            CategoryName = c.CategoryName,

                            CourseCount = c.Courses.Count
                        })
                        .ToListAsync()
            };

            // Teacher-only statistics

            if (isTeacher)
            {
                var userCounts = await _context.Users
                    .GroupBy(u => u.Designation)
                    .Select(g => new
                    {
                        Designation = g.Key,
                        Count = g.Count()
                    })
                    .ToListAsync();

                dashboard.TotalUsers =
                    userCounts.Sum(x => x.Count);

                dashboard.TotalStudents =
                    userCounts
                        .Where(x =>
                            x.Designation == Roles.Student)
                        .Sum(x => x.Count);

                dashboard.TotalTeachers =
                    userCounts
                        .Where(x =>
                            x.Designation == Roles.Teacher)
                        .Sum(x => x.Count);
            }

            return dashboard;
        }
    }
}
