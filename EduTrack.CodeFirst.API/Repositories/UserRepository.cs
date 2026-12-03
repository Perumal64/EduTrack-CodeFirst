
using EduTrack.CodeFirst.API.Data;
using EduTrack.CodeFirst.API.Models;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace EduTrack.CodeFirst.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        // Constructor Dependency Injection
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // 1. FIND USER BY EMAIL
        // =====================================

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // =====================================
        // 2. FIND USER BY ID
        // =====================================

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        // =====================================
        // 3. CHECK DUPLICATE EMAIL
        // =====================================

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }

        // =====================================
        // 4. CREATE USER
        // =====================================

        public async Task<bool> CreateAsync(User user)
        {
            await _context.Users.AddAsync(user);

            try
            {
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlException
                    && sqlException.Number is 2601 or 2627)
            {
                // Handle duplicate email constraint
                _context.Entry(user).State = EntityState.Detached;

                return false;
            }
        }
    }
}
