namespace ElRehabPrinting.API.Helpers
{
    public static class FileHelper
    {
        private static readonly Dictionary<string, byte[]> _signatures = new()
        {
            { "application/pdf", new byte[] { 0x25, 0x50, 0x44, 0x46 } },
            { "image/png",       new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
            { "image/jpeg",      new byte[] { 0xFF, 0xD8, 0xFF } },
            { "image/tiff",      new byte[] { 0x49, 0x49, 0x2A, 0x00 } },
        };

        private const long MaxFileSizeBytes = 52_428_800; // 50 MB

        public static bool IsAllowedMimeType(IFormFile file, out string mimeType)
        {
            using var stream = file.OpenReadStream();
            var header = new byte[4];
            stream.Read(header, 0, 4);

            foreach (var (mime, sig) in _signatures)
            {
                if (header.Take(sig.Length).SequenceEqual(sig))
                {
                    mimeType = mime;
                    return true;
                }
            }

            mimeType = string.Empty;
            return false;
        }

        public static bool IsAllowedSize(IFormFile file)
            => file.Length <= MaxFileSizeBytes;

        public static string SanitizeFileName(string fileName)
        {
            var name = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);
            var safe = new string(name
                .Replace(" ", "_")
                .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-')
                .ToArray());
            return safe + ext.ToLowerInvariant();
        }

        public static string BuildStoredFileName(int orderId, string originalFileName)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var safe = SanitizeFileName(originalFileName);
            return $"{orderId}_{timestamp}_{safe}";
        }
    }
}