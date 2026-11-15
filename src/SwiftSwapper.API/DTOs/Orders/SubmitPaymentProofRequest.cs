using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SwiftSwapper.API.DTOs.Orders
{
    public class SubmitPaymentProofRequest
    {
        [Required]
        public IFormFile File { get; set; } = null!;

        public string? TransactionReference { get; set; }
    }
}