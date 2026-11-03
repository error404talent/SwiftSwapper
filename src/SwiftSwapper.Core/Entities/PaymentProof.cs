namespace SwiftSwapper.Core.Entities
{
    public class PaymentProof
    {
        public int ProofId { get; set; }

        public int OrderKey { get; set; }

        public int? StoredFileId { get; set; }

        public string? TransactionReference { get; set; }

        public DateTime SubmittedAt { get; set; }

        public string ReviewStatus { get; set; } = "Pending";

        public string? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? RejectionReason { get; set; }
    }
}