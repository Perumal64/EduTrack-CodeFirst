using EduTrack.CodeFirst.API.DTOs.Dashboard;

namespace EduTrack.CodeFirst.API.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<DashboardDto> GetStatisticsAsync(
            bool isTeacher);
    }
}