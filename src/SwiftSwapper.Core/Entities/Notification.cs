namespace SwiftSwapper.Core.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public string UserKey { get; set; } = string.Empty;

        public string NotificationType { get; set; } = string.Empty;

        public string Channel { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? SentAt { get; set; }

        public bool IsRead { get; set; } = false;

        public string DeliveryStatus { get; set; } = "Pending";
    }
}