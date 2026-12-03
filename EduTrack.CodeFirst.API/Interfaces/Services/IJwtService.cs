using EduTrack.CodeFirst.API.Models;

namespace EduTrack.CodeFirst.API.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}