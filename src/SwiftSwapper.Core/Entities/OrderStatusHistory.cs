namespace SwiftSwapper.Core.Entities
{
    public class OrderStatusHistory
    {
        public int HistoryId { get; set; }

        public int OrderKey { get; set; }

        public string? PreviousStatus { get; set; }

        public string NewStatus { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }

        public string? ChangedBy { get; set; }

        public string? Reason { get; set; }
    }
}