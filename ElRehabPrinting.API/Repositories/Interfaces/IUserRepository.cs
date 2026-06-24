using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IUserRepository: IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task<User?> GetWithEmployeeAsync(int userId);
    }
}
