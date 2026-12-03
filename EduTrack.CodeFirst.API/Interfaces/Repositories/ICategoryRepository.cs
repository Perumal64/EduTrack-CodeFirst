using EduTrack.CodeFirst.API.DTOs.Categories;

namespace EduTrack.CodeFirst.API.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetAllAsync();

        Task<bool> ExistsAsync(int categoryId);
    }
}