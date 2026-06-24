using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IAttendanceRepository:IGenericRepository<Attendance>
    {
        Task<IEnumerable<Attendance>> GetByEmployeeAsync(int employeeId);
        Task<Attendance?> GetByEmployeeAndDateAsync(int employeeId, DateOnly date);
        Task<IEnumerable<Attendance>> GetByDateAsync(DateOnly date);
    }
}
