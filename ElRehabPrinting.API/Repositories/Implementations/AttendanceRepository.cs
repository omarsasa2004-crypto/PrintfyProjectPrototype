using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class AttendanceRepository:GenericRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(AppDbContext context):base(context)
        { }

        public async Task<IEnumerable<Attendance>> GetByDateAsync(DateOnly date)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a=>a.Attendance_Date==date)
                .ToListAsync();
        }

        public async Task<Attendance?> GetByEmployeeAndDateAsync(int employeeId, DateOnly date)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Employee_Id == employeeId && a.Attendance_Date == date);
        }

        public async Task<IEnumerable<Attendance>> GetByEmployeeAsync(int employeeId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a => a.Employee_Id == employeeId)
                .ToListAsync();
        }
    }
}
