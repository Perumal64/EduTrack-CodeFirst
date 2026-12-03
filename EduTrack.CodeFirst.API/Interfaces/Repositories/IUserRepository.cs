using EduTrack.CodeFirst.API.Models;

namespace EduTrack.CodeFirst.API.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(int userId);

        Task<bool> EmailExistsAsync(string email);

        Task<bool> CreateAsync(User user);
    }
}