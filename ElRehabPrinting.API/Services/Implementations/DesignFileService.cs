using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.DesignFiles;
using ElRehabPrinting.API.Helpers;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class DesignFileService : IDesignFileService
    {
        private readonly IDesignFileRepository _repo;
        private readonly IFileStorageService _storage;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public DesignFileService(IDesignFileRepository repo, IFileStorageService storage,
            IMapper mapper, AppDbContext context)
        {
            _repo = repo;
            _storage = storage;
            _mapper = mapper;
            _context = context;
        }

        public async Task<DesignFileResponseDto> UploadAsync(IFormFile file, int orderId, int userId)
        {
            ValidateFile(file);
            FileHelper.IsAllowedMimeType(file, out var mimeType);

            var storedName = FileHelper.BuildStoredFileName(orderId, file.FileName);
            var storedPath = await _storage.SaveAsync(file, storedName);

            var entity = new DesignFile
            {
                Order_Id = orderId,
                User_Id = userId,
                Original_FileName = file.FileName,
                Stored_Path = storedPath,
                Mime_Type = mimeType,
                File_Size_Bytes = file.Length,
                Uploaded_At = DateTime.UtcNow,
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return _mapper.Map<DesignFileResponseDto>(entity);
        }

        public async Task<DesignFileResponseDto?> GetByOrderIdAsync(int orderId)
        {
            var entity = await _repo.GetByOrderIdAsync(orderId);
            return entity is null ? null : _mapper.Map<DesignFileResponseDto>(entity);
        }

        public async Task<(Stream stream, string mime, string fileName)> DownloadAsync(int fileId)
        {
            var entity = await _repo.GetByIdAsync(fileId)
                ?? throw new KeyNotFoundException($"Design file #{fileId} not found.");

            var stream = await _storage.GetStreamAsync(entity.Stored_Path);
            return (stream, entity.Mime_Type, entity.Original_FileName);
        }

        public async Task<DesignFileResponseDto> ReplaceAsync(int orderId, IFormFile file, int userId)
        {
            var existing = await _repo.GetByOrderIdAsync(orderId)
                ?? throw new KeyNotFoundException($"No design file found for order #{orderId}.");

            var order = await _context.Orders.FindAsync(orderId)
                ?? throw new KeyNotFoundException($"Order #{orderId} not found.");

            if (order.Order_Status != "PENDING")
                throw new InvalidOperationException(
                    "Design file can only be replaced while the order is PENDING.");

            ValidateFile(file);
            FileHelper.IsAllowedMimeType(file, out var mimeType);

            await _storage.DeleteAsync(existing.Stored_Path);

            var storedName = FileHelper.BuildStoredFileName(orderId, file.FileName);
            var storedPath = await _storage.SaveAsync(file, storedName);

            existing.Original_FileName = file.FileName;
            existing.Stored_Path = storedPath;
            existing.Mime_Type = mimeType;
            existing.File_Size_Bytes = file.Length;
            existing.Uploaded_At = DateTime.UtcNow;
            existing.User_Id = userId;

            _repo.Update(existing);
            await _repo.SaveChangesAsync();

            return _mapper.Map<DesignFileResponseDto>(existing);
        }

        private void ValidateFile(IFormFile file)
        {
            if (!FileHelper.IsAllowedMimeType(file, out _))
                throw new ArgumentException("File type not allowed. Accepted: PDF, PNG, JPG, TIFF.");

            if (!FileHelper.IsAllowedSize(file))
                throw new ArgumentException("File exceeds the 50 MB size limit.");
        }
    }
}
