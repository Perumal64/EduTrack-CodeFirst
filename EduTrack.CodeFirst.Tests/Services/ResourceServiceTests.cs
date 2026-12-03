
using EduTrack.CodeFirst.API.DTOs.Resources;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Models;
using EduTrack.CodeFirst.API.Services;
using Moq;
using Xunit;

namespace EduTrack.CodeFirst.Tests.Services
{
    public class ResourceServiceTests
    {
        private readonly Mock<IResourceRepository> _repository;

        private readonly Mock<ICourseRepository> _courses;

        private readonly ResourceService _service;

        public ResourceServiceTests()
        {
            _repository = new Mock<IResourceRepository>();

            _courses = new Mock<ICourseRepository>();

            _service = new ResourceService(
                _repository.Object,
                _courses.Object);
        }

        private static CreateResourceDto CreateDto()
        {
            return new CreateResourceDto
            {
                CourseId = 1,
                Title = "EF Core Documentation",
                ResourceUrl =
                    "https://learn.microsoft.com/en-us/ef/core/"
            };
        }

        // TEST 1 - Valid resource creation

        [Fact]
        public async Task Create_ValidResource_ReturnsId()
        {
            var dto = CreateDto();

            _courses
                .Setup(r => r.ExistsAsync(1))
                .ReturnsAsync(true);

            _repository
                .Setup(r => r.CreateAsync(
                    It.IsAny<Resource>()))
                .ReturnsAsync(5);

            int result =
                await _service.CreateAsync(dto);

            Assert.Equal(5, result);

            _repository.Verify(
                r => r.CreateAsync(It.Is<Resource>(
                    x => x.Title == dto.Title &&
                         x.CourseId == 1)),
                Times.Once);
        }

        // TEST 2 - Invalid resource URL

        [Fact]
        public async Task Create_InvalidUrl_ThrowsException()
        {
            var dto = CreateDto();

            dto.ResourceUrl = "invalid-url";

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(dto));

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<Resource>()),
                Times.Never);
        }

        // TEST 3 - Non-existing course

        [Fact]
        public async Task Create_UnknownCourse_ThrowsException()
        {
            var dto = CreateDto();

            _courses
                .Setup(r => r.ExistsAsync(1))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(dto));

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<Resource>()),
                Times.Never);
        }

        // TEST 4 - Update existing resource

        [Fact]
        public async Task Update_ExistingResource_ReturnsTrue()
        {
            var resource = new Resource
            {
                ResourceId = 1,
                CourseId = 1,
                Title = "Old Title"
            };

            _repository
                .Setup(r => r.GetTrackedAsync(1))
                .ReturnsAsync(resource);

            _courses
                .Setup(r => r.ExistsAsync(1))
                .ReturnsAsync(true);

            _repository
                .Setup(r => r.UpdateAsync(resource))
                .Returns(Task.CompletedTask);

            var dto = new UpdateResourceDto
            {
                CourseId = 1,
                Title = "Updated Learning Guide",
                ResourceUrl = "https://react.dev/learn"
            };

            bool result =
                await _service.UpdateAsync(1, dto);

            Assert.True(result);
            Assert.Equal(dto.Title, resource.Title);
            Assert.Equal(dto.ResourceUrl, resource.ResourceUrl);

            _repository.Verify(
                r => r.UpdateAsync(resource),
                Times.Once);
        }

        // TEST 5 - Delete existing resource

        [Fact]
        public async Task Delete_ExistingResource_ReturnsTrue()
        {
            var resource = new Resource
            {
                ResourceId = 1,
                CourseId = 1
            };

            _repository
                .Setup(r => r.GetTrackedAsync(1))
                .ReturnsAsync(resource);

            _repository
                .Setup(r => r.DeleteAsync(resource))
                .Returns(Task.CompletedTask);

            bool result =
                await _service.DeleteAsync(1);

            Assert.True(result);

            _repository.Verify(
                r => r.DeleteAsync(resource),
                Times.Once);
        }
    }
}
