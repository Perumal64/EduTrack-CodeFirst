
using EduTrack.CodeFirst.API.Constants;
using EduTrack.CodeFirst.API.DTOs.Courses;
using EduTrack.CodeFirst.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduTrack.CodeFirst.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        // GET ALL COURSES

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] int? categoryId)
        {
            var courses =
                await _service.GetAllAsync(
                    search, categoryId);

            return Ok(courses);
        }

        // GET COURSE BY ID

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course =
                await _service.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound(new
                {
                    message = "Course not found."
                });
            }

            return Ok(course);
        }

        // CREATE - TEACHER ONLY

        [Authorize(Roles = Roles.Teacher)]
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateCourseDto dto)
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out int userId))
            {
                return Unauthorized();
            }

            int courseId =
                await _service.CreateAsync(dto, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = courseId },
                new
                {
                    message = "Course created successfully.",
                    courseId
                });
        }

        // UPDATE - TEACHER ONLY

        [Authorize(Roles = Roles.Teacher)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateCourseDto dto)
        {
            bool updated =
                await _service.UpdateAsync(id, dto);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Course not found."
                });
            }

            return Ok(new
            {
                message = "Course updated successfully."
            });
        }

        // DELETE - TEACHER ONLY

        [Authorize(Roles = Roles.Teacher)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Course not found."
                });
            }

            return Ok(new
            {
                message = "Course deleted successfully."
            });
        }
    }
}
