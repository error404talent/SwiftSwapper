
using Microsoft.EntityFrameworkCore;
using SwiftSwapper.Core.Entities;
using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Infrastructure.Data;

namespace SwiftSwapper.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateNotificationAsync(
            string userKey,
            string notificationType,
            string message)
        {
            var preferences = await _context.NotificationPreferences
                .FirstOrDefaultAsync(p => p.UserKey == userKey);

            // Website notifications are enabled by default.
            if (preferences != null && !preferences.WebsiteEnabled)
                return;

            var notification = new Notification
            {
                UserKey = userKey,
                NotificationType = notificationType,
                Channel = "Website",
                Message = message,
                CreatedAt = DateTime.UtcNow,
                SentAt = DateTime.UtcNow,
                IsRead = false,
                DeliveryStatus = "Sent"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(
            string userKey)
        {
            return await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserKey == userKey)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();
        }

        public async Task<bool> MarkAsReadAsync(
            int notificationId,
            string userKey)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == notificationId &&
                    n.UserKey == userKey);

            if (notification == null)
                return false;

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> GetUnreadCountAsync(string userKey)
        {
            return await _context.Notifications
                .CountAsync(n =>
                    n.UserKey == userKey &&
                    !n.IsRead);
        }
    }
}
