namespace SwiftSwapper.Core.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(
            Stream fileStream,
            string fileExtension);

        Task<Stream> GetFileAsync(string storageReference);

        Task DeleteFileAsync(string storageReference);
    }
}