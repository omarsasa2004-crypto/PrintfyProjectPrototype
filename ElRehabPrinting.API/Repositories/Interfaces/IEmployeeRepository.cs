using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IEmployeeRepository:IGenericRepository<Employee>
    {
        Task<Employee?> GetByUserIdAsync(int userId);
        Task<IEnumerable<Employee>> GetActiveEmployeesAsync();
        Task<Employee?> GetWithAttendanceAsync(int employeeId);
    }
}
