namespace SwiftSwapper.Core.Entities
{
    public class StoredFile
    {
        public int StoredFileId { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string StorageReference { get; set; } = string.Empty;

        public string FileType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public string UploadedBy { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        public string? DeletedBy { get; set; }
    }
}