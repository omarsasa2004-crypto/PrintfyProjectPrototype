using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Data;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await  _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetWithEmployeeAsync(int userId)
        {
            return await _dbSet.Include(u => u.Employee)
                 .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}
