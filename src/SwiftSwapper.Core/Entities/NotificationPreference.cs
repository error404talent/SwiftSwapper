namespace SwiftSwapper.Core.Entities
{
    public class NotificationPreference
    {
        public int PreferenceId { get; set; }

        public string UserKey { get; set; } = string.Empty;

        public bool WebsiteEnabled { get; set; } = true;

        public bool EmailEnabled { get; set; } = true;

        public bool TelegramEnabled { get; set; } = false;
    }
}