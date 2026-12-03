
using EduTrack.CodeFirst.API.Data;
using EduTrack.CodeFirst.API.DTOs.Resources;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduTrack.CodeFirst.API.Repositories
{
    public class ResourceRepository : IResourceRepository
    {
        private readonly ApplicationDbContext _context;

        public ResourceRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        private static readonly
            Expression<Func<Resource, ResourceDto>>
            Projection = r => new ResourceDto
            {
                ResourceId = r.ResourceId,
                CourseId = r.CourseId,
                CourseName = r.Course.CourseName,
                Title = r.Title,
                ResourceUrl = r.ResourceUrl,
                CreatedAt = r.CreatedAt
            };

        // GET ALL RESOURCES

        public async Task<List<ResourceDto>> GetAllAsync(
            int? courseId)
        {
            var query = _context.Resources
                .AsNoTracking()
                .AsQueryable();

            if (courseId.HasValue)
            {
                query = query.Where(r =>
                    r.CourseId == courseId.Value);
            }

            return await query
                .OrderByDescending(r => r.ResourceId)
                .Select(Projection)
                .ToListAsync();
        }

        // GET RESOURCE BY ID

        public async Task<ResourceDto?> GetByIdAsync(
            int resourceId)
        {
            return await _context.Resources
                .AsNoTracking()
                .Where(r => r.ResourceId == resourceId)
                .Select(Projection)
                .FirstOrDefaultAsync();
        }

        // GET TRACKED RESOURCE

        public async Task<Resource?> GetTrackedAsync(
            int resourceId)
        {
            return await _context.Resources
                .FindAsync(resourceId);
        }

        // CREATE RESOURCE

        public async Task<int> CreateAsync(
            Resource resource)
        {
            await _context.Resources.AddAsync(resource);

            await _context.SaveChangesAsync();

            return resource.ResourceId;
        }

        // UPDATE RESOURCE

        public async Task UpdateAsync(Resource resource)
        {
            await _context.SaveChangesAsync();
        }

        // DELETE RESOURCE

        public async Task DeleteAsync(Resource resource)
        {
            _context.Resources.Remove(resource);

            await _context.SaveChangesAsync();
        }
    }
}
