namespace SwiftSwapper.Core.Entities
{
    public class IdentityVerification
    {
        public int VerificationId { get; set; }

        public string UserKey { get; set; } = string.Empty;

        public int StoredFileId { get; set; }

        public string DocumentType { get; set; } = string.Empty;

        public string? DocumentNumber { get; set; }

        public DateTime SubmittedAt { get; set; }

        public string VerificationStatus { get; set; } = "Pending";

        public string? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? RejectionReason { get; set; }
    }
}