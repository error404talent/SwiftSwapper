using SwiftSwapper.Core.Entities;

namespace SwiftSwapper.Core.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(
            string userKey,
            string notificationType,
            string message);

        Task<List<Notification>> GetUserNotificationsAsync(
            string userKey);

        Task<bool> MarkAsReadAsync(
            int notificationId,
            string userKey);

        Task<int> GetUnreadCountAsync(string userKey);
    }
}