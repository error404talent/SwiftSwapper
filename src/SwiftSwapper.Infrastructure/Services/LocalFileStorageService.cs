
using SwiftSwapper.Core.Interfaces;

namespace SwiftSwapper.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _storagePath;

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".pdf"
            };

        public LocalFileStorageService(string storagePath)
        {
            _storagePath = storagePath;
            Directory.CreateDirectory(_storagePath);
        }

        public async Task<string> SaveFileAsync(
            Stream fileStream,
            string fileExtension)
        {
            var extension = fileExtension.ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException("Unsupported file type.");

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(_storagePath, fileName);

            await using var output = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true);

            await fileStream.CopyToAsync(output);

            return fileName;
        }

        public Task<Stream> GetFileAsync(string storageReference)
        {
            var fileName = Path.GetFileName(storageReference);

            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName != storageReference)
            {
                throw new InvalidOperationException("Invalid storage reference.");
            }

            var filePath = Path.Combine(_storagePath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Stored file not found.");

            Stream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            return Task.FromResult(stream);
        }

        public Task DeleteFileAsync(string storageReference)
        {
            var fileName = Path.GetFileName(storageReference);

            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName != storageReference)
            {
                throw new InvalidOperationException("Invalid storage reference.");
            }

            var filePath = Path.Combine(_storagePath, fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }
    }
}
