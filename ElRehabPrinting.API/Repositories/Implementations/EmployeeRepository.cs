using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(e => e.Is_Active)
                .ToListAsync();
        }

        public async Task<Employee?> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.User_Id == userId);
        }

        public async Task<Employee?> GetWithAttendanceAsync(int employeeId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(e=>e.Attendances)
                .FirstOrDefaultAsync(e => e.Id == employeeId);
        }
    }
}
