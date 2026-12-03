
using EduTrack.CodeFirst.API.DTOs.Resources;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Interfaces.Services;
using EduTrack.CodeFirst.API.Models;

namespace EduTrack.CodeFirst.API.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceRepository _repository;

        private readonly ICourseRepository _courseRepository;

        public ResourceService(
            IResourceRepository repository,
            ICourseRepository courseRepository)
        {
            _repository = repository;
            _courseRepository = courseRepository;
        }

        public async Task<List<ResourceDto>> GetAllAsync(
            int? courseId)
        {
            return await _repository.GetAllAsync(courseId);
        }

        public async Task<ResourceDto?> GetByIdAsync(
            int resourceId)
        {
            return await _repository.GetByIdAsync(resourceId);
        }

        // CREATE

        public async Task<int> CreateAsync(
            CreateResourceDto dto)
        {
            await ValidateAsync(dto);

            var resource = new Resource
            {
                CourseId = dto.CourseId,

                Title = dto.Title.Trim(),

                ResourceUrl = dto.ResourceUrl.Trim(),

                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateAsync(resource);
        }

        // UPDATE

        public async Task<bool> UpdateAsync(
            int resourceId,
            UpdateResourceDto dto)
        {
            var resource =
                await _repository.GetTrackedAsync(resourceId);

            if (resource == null)
            {
                return false;
            }

            await ValidateAsync(dto);

            resource.CourseId = dto.CourseId;

            resource.Title = dto.Title.Trim();

            resource.ResourceUrl = dto.ResourceUrl.Trim();

            await _repository.UpdateAsync(resource);

            return true;
        }

        // DELETE

        public async Task<bool> DeleteAsync(int resourceId)
        {
            var resource =
                await _repository.GetTrackedAsync(resourceId);

            if (resource == null)
            {
                return false;
            }

            await _repository.DeleteAsync(resource);

            return true;
        }

        // VALIDATION

        private async Task ValidateAsync(
            CreateResourceDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException(
                    "Resource details are required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Title) ||
                dto.Title.Trim().Length < 2 ||
                dto.Title.Length > 200)
            {
                throw new ArgumentException(
                    "Enter a valid resource title.");
            }

            if (string.IsNullOrWhiteSpace(dto.ResourceUrl) ||
                dto.ResourceUrl.Length > 2048 ||
                !Uri.TryCreate(
                    dto.ResourceUrl.Trim(),
                    UriKind.Absolute,
                    out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                throw new ArgumentException(
                    "Enter a valid HTTP or HTTPS URL.");
            }

            bool exists =
                await _courseRepository.ExistsAsync(
                    dto.CourseId);

            if (!exists)
            {
                throw new ArgumentException(
                    "Selected course does not exist.");
            }
        }
    }
}
