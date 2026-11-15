namespace SwiftSwapper.API.DTOs
{
    public class UpdateVerificationStatusRequest
    {
        public string Status { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }
    }
}