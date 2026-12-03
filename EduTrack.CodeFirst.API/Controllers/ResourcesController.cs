
using EduTrack.CodeFirst.API.Constants;
using EduTrack.CodeFirst.API.DTOs.Resources;
using EduTrack.CodeFirst.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.CodeFirst.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceService _service;

        public ResourcesController(IResourceService service)
        {
            _service = service;
        }

        // GET ALL RESOURCES

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? courseId)
        {
            var resources =
                await _service.GetAllAsync(courseId);

            return Ok(resources);
        }

        // GET RESOURCE BY ID

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var resource =
                await _service.GetByIdAsync(id);

            if (resource == null)
            {
                return NotFound(new
                {
                    message = "Resource not found."
                });
            }

            return Ok(resource);
        }

        // CREATE

        [Authorize(Roles = Roles.Teacher)]
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateResourceDto dto)
        {
            int resourceId =
                await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = resourceId },
                new
                {
                    message = "Resource created successfully.",
                    resourceId
                });
        }

        // UPDATE

        [Authorize(Roles = Roles.Teacher)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateResourceDto dto)
        {
            bool updated =
                await _service.UpdateAsync(id, dto);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Resource not found."
                });
            }

            return Ok(new
            {
                message = "Resource updated successfully."
            });
        }

        // DELETE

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
                    message = "Resource not found."
                });
            }

            return Ok(new
            {
                message = "Resource deleted successfully."
            });
        }
    }
}
