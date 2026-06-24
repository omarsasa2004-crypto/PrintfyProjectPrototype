namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(IFormFile file, string storedFileName);
        Task DeleteAsync(string storedPath);
        Task<Stream> GetStreamAsync(string storedPath);
    }
}