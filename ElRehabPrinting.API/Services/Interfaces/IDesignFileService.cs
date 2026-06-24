using ElRehabPrinting.API.DTOs.DesignFiles;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IDesignFileService
    {
        Task<DesignFileResponseDto> UploadAsync(IFormFile file, int orderId, int userId);
        Task<DesignFileResponseDto?> GetByOrderIdAsync(int orderId);
        Task<(Stream stream, string mime, string fileName)> DownloadAsync(int fileId);
        Task<DesignFileResponseDto> ReplaceAsync(int orderId, IFormFile file, int userId);
    }
}
