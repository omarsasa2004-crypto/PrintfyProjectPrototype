using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IDesignFileRepository:IGenericRepository<DesignFile>
    {
        Task<DesignFile?> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<DesignFile>> GetByUserIdAsync(int userId);
        Task<DesignFile?> GetWithDetailsAsync(int designFileId);
    }
}
