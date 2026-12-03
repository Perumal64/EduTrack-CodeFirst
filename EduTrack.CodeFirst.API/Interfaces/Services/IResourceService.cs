using EduTrack.CodeFirst.API.DTOs.Resources;

namespace EduTrack.CodeFirst.API.Interfaces.Services
{
    public interface IResourceService
    {
        Task<List<ResourceDto>> GetAllAsync(int? courseId);

        Task<ResourceDto?> GetByIdAsync(int resourceId);

        Task<int> CreateAsync(CreateResourceDto dto);

        Task<bool> UpdateAsync(
            int resourceId,
            UpdateResourceDto dto);

        Task<bool> DeleteAsync(int resourceId);
    }
}