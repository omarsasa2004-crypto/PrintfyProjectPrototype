using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _rootPath;

        public LocalFileStorageService(IConfiguration config)
        {
            _rootPath = config["FileStorage:RootPath"]
                ?? throw new InvalidOperationException("FileStorage:RootPath is not configured.");
        }

        public async Task<string> SaveAsync(IFormFile file, string storedFileName)
        {
            Directory.CreateDirectory(_rootPath);
            var fullPath = Path.Combine(_rootPath, storedFileName);

            await using var stream = File.Create(fullPath);
            await file.CopyToAsync(stream);

            return fullPath;
        }

        public Task DeleteAsync(string storedPath)
        {
            if (File.Exists(storedPath))
                File.Delete(storedPath);

            return Task.CompletedTask;
        }

        public Task<Stream> GetStreamAsync(string storedPath)
        {
            if (!File.Exists(storedPath))
                throw new KeyNotFoundException($"File not found: {Path.GetFileName(storedPath)}");

            Stream stream = File.OpenRead(storedPath);
            return Task.FromResult(stream);
        }
    }
}