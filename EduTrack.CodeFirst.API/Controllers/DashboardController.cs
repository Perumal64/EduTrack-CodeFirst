using EduTrack.CodeFirst.API.Constants;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.CodeFirst.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardRepository _repository;

        public DashboardController(
            IDashboardRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {
            bool isTeacher =
                User.IsInRole(Roles.Teacher);

            var statistics =
                await _repository.GetStatisticsAsync(
                    isTeacher);

            return Ok(statistics);
        }
    }
}