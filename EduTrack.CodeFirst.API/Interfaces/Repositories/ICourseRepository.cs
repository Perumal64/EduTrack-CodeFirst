using EduTrack.CodeFirst.API.DTOs.Courses;
using EduTrack.CodeFirst.API.Models;

namespace EduTrack.CodeFirst.API.Interfaces.Repositories
{
    public interface ICourseRepository
    {
        Task<List<CourseDto>> GetAllAsync(
            string? search,
            int? categoryId);

        Task<CourseDto?> GetByIdAsync(int courseId);

        Task<Course?> GetTrackedAsync(int courseId);

        Task<bool> ExistsAsync(int courseId);

        Task<int> CreateAsync(Course course);

        Task UpdateAsync(Course course);

        Task DeleteAsync(Course course);
    }
}