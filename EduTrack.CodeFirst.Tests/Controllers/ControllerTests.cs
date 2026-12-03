
using EduTrack.CodeFirst.API.Constants;
using EduTrack.CodeFirst.API.Controllers;
using EduTrack.CodeFirst.API.DTOs.Dashboard;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Reflection;
using System.Security.Claims;
using Xunit;

namespace EduTrack.CodeFirst.Tests.Controllers
{
    public class ControllerTests
    {
        private static DashboardController CreateDashboard(
            IDashboardRepository repository,
            string role)
        {
            var identity = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "1"),
                    new Claim(ClaimTypes.Role, role)
                },
                "TestAuthentication");

            var controller =
                new DashboardController(repository);

            controller.ControllerContext =
                new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(identity)
                    }
                };

            return controller;
        }

        // TEST 1 - Teacher dashboard

        [Fact]
        public async Task TeacherDashboard_ReturnsUserStatistics()
        {
            var repository =
                new Mock<IDashboardRepository>();

            repository
                .Setup(r => r.GetStatisticsAsync(true))
                .ReturnsAsync(new DashboardDto
                {
                    TotalCourses = 4,
                    TotalResources = 6,
                    TotalCategories = 5,
                    TotalUsers = 10,
                    TotalStudents = 8,
                    TotalTeachers = 2
                });

            var controller = CreateDashboard(
                repository.Object, Roles.Teacher);

            var result =
                await controller.GetStatistics();

            var ok = Assert.IsType<OkObjectResult>(result);

            var data =
                Assert.IsType<DashboardDto>(ok.Value);

            Assert.Equal(10, data.TotalUsers);
            Assert.Equal(8, data.TotalStudents);
            Assert.Equal(2, data.TotalTeachers);

            repository.Verify(
                r => r.GetStatisticsAsync(true),
                Times.Once);
        }

        // TEST 2 - Student dashboard

        [Fact]
        public async Task StudentDashboard_RequestsReadOnlyStatistics()
        {
            var repository =
                new Mock<IDashboardRepository>();

            repository
                .Setup(r => r.GetStatisticsAsync(false))
                .ReturnsAsync(new DashboardDto
                {
                    TotalCourses = 4,
                    TotalResources = 6,
                    TotalCategories = 5
                });

            var controller = CreateDashboard(
                repository.Object, Roles.Student);

            var result =
                await controller.GetStatistics();

            var ok = Assert.IsType<OkObjectResult>(result);

            var data =
                Assert.IsType<DashboardDto>(ok.Value);

            Assert.Equal(4, data.TotalCourses);
            Assert.Null(data.TotalUsers);
            Assert.Null(data.TotalStudents);
            Assert.Null(data.TotalTeachers);

            repository.Verify(
                r => r.GetStatisticsAsync(false),
                Times.Once);
        }

        // TEST 3 - Course mutation authorization

        [Fact]
        public void CourseMutationMethods_RequireTeacherRole()
        {
            AssertTeacherAuthorization(
                typeof(CoursesController));
        }

        // TEST 4 - Resource mutation authorization

        [Fact]
        public void ResourceMutationMethods_RequireTeacherRole()
        {
            AssertTeacherAuthorization(
                typeof(ResourcesController));
        }

        // TEST 5 - Read endpoints require authentication

        [Fact]
        public void CatalogControllers_RequireAuthentication()
        {
            Type[] controllers =
            {
                typeof(CategoriesController),
                typeof(CoursesController),
                typeof(ResourcesController),
                typeof(DashboardController)
            };

            foreach (var controller in controllers)
            {
                var authorization =
                    controller.GetCustomAttribute
                        <AuthorizeAttribute>();

                Assert.NotNull(authorization);
            }
        }

        private static void AssertTeacherAuthorization(
            Type controllerType)
        {
            string[] methods =
            {
                "Create",
                "Update",
                "Delete"
            };

            foreach (string methodName in methods)
            {
                var method =
                    controllerType.GetMethod(methodName);

                Assert.NotNull(method);

                var authorization =
                    method.GetCustomAttribute
                        <AuthorizeAttribute>();

                Assert.NotNull(authorization);

                Assert.Equal(
                    Roles.Teacher,
                    authorization.Roles);
            }
        }
    }
}
