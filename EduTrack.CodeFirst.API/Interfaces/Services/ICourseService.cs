using EduTrack.CodeFirst.API.DTOs.Courses;

namespace EduTrack.CodeFirst.API.Interfaces.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllAsync(
            string? search,
            int? categoryId);

        Task<CourseDto?> GetByIdAsync(int courseId);

        Task<int> CreateAsync(
            CreateCourseDto dto,
            int userId);

        Task<bool> UpdateAsync(
            int courseId,
            UpdateCourseDto dto);

        Task<bool> DeleteAsync(int courseId);
    }
}