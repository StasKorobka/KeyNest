using KeyNest.Areas.Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace KeyNest.Data.Services
{
    public class UserService
    {
        private readonly GenreDbContext _context;

        public UserService(GenreDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }
}