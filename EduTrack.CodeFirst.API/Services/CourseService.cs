
using EduTrack.CodeFirst.API.DTOs.Courses;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Interfaces.Services;
using EduTrack.CodeFirst.API.Models;

namespace EduTrack.CodeFirst.API.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;

        private readonly ICategoryRepository _categoryRepository;

        public CourseService(
            ICourseRepository repository,
            ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CourseDto>> GetAllAsync(
            string? search,
            int? categoryId)
        {
            return await _repository.GetAllAsync(
                search, categoryId);
        }

        public async Task<CourseDto?> GetByIdAsync(
            int courseId)
        {
            return await _repository.GetByIdAsync(courseId);
        }

        // CREATE

        public async Task<int> CreateAsync(
            CreateCourseDto dto,
            int userId)
        {
            await ValidateAsync(dto);

            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.");
            }

            var course = new Course
            {
                CourseName = dto.CourseName.Trim(),

                Description = dto.Description.Trim(),

                CategoryId = dto.CategoryId,

                CreatedBy = userId,

                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateAsync(course);
        }

        // UPDATE

        public async Task<bool> UpdateAsync(
            int courseId,
            UpdateCourseDto dto)
        {
            var course =
                await _repository.GetTrackedAsync(courseId);

            if (course == null)
            {
                return false;
            }

            await ValidateAsync(dto);

            course.CourseName = dto.CourseName.Trim();

            course.Description = dto.Description.Trim();

            course.CategoryId = dto.CategoryId;

            course.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(course);

            return true;
        }

        // DELETE

        public async Task<bool> DeleteAsync(int courseId)
        {
            var course =
                await _repository.GetTrackedAsync(courseId);

            if (course == null)
            {
                return false;
            }

            await _repository.DeleteAsync(course);

            return true;
        }

        // BUSINESS VALIDATION

        private async Task ValidateAsync(CreateCourseDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException(
                    "Course details are required.");
            }

            if (string.IsNullOrWhiteSpace(dto.CourseName) ||
                dto.CourseName.Trim().Length < 2 ||
                dto.CourseName.Length > 150)
            {
                throw new ArgumentException(
                    "Course name must contain 2 to 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(dto.Description) ||
                dto.Description.Length > 1000)
            {
                throw new ArgumentException(
                    "Enter a valid course description.");
            }

            bool categoryExists =
                await _categoryRepository.ExistsAsync(
                    dto.CategoryId);

            if (!categoryExists)
            {
                throw new ArgumentException(
                    "Selected category does not exist.");
            }
        }
    }
}
