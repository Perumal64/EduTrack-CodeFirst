using EduTrack.CodeFirst.API.DTOs.Resources;
using EduTrack.CodeFirst.API.Models;

namespace EduTrack.CodeFirst.API.Interfaces.Repositories
{
    public interface IResourceRepository
    {
        Task<List<ResourceDto>> GetAllAsync(int? courseId);

        Task<ResourceDto?> GetByIdAsync(int resourceId);

        Task<Resource?> GetTrackedAsync(int resourceId);

        Task<int> CreateAsync(Resource resource);

        Task UpdateAsync(Resource resource);

        Task DeleteAsync(Resource resource);
    }
}