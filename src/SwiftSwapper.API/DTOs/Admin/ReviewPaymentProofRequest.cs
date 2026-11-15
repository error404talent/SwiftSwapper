using System.ComponentModel.DataAnnotations;

namespace SwiftSwapper.API.DTOs.Admin
{
    public class ReviewPaymentProofRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        public string? RejectionReason { get; set; }
    }
}