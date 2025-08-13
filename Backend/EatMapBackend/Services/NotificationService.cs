using EatMapBackend.Dtos.Notification;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EatMapBackend.Dtos;

namespace EatMapBackend.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationPreviewDto>> GetNotificationsAsync(int memberId, bool? isRead);
        Task<bool> MarkAsReadAsync(int notificationId, int memberId);
        Task<int> MarkAllAsReadAsync(int memberId);
        Task<int> GetUnreadCountAsync(int memberId);
        Task<bool> DeleteNotificationAsync(int notificationId, int memberId);
        Task<bool> SendPushNotificationAsync(SendPushNotificationDto dto);
        Task<PagedResult<NotificationPreviewDto>> GetAllNotificationsAsync(PagingParameters pagingParameters);
        Task<bool> CreateNotificationAsync(int receiverMemberId, string notificationType, string title, string content, string targetType = null, int? targetId = null, int? senderMemberId = null, string senderType = "System");
    }

    public class NotificationService : INotificationService
    {
        private readonly EatMapV2Context _context;

        public NotificationService(EatMapV2Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NotificationPreviewDto>> GetNotificationsAsync(int memberId, bool? isRead)
        {
            var query = _context.Notifications.Where(n => n.ReceiverMemberId == memberId);

            if (isRead.HasValue)
            {
                query = query.Where(n => n.IsRead == isRead.Value);
            }

            return await query.OrderByDescending(n => n.CreatedDate)
                                .Select(n => new NotificationPreviewDto
                                {
                                    NotificationId = n.NotificationId,
                                    Title = n.Title,
                                    Content = n.Content,
                                    CreatedDate = n.CreatedDate,
                                    IsRead = n.IsRead,
                                    TargetType = n.TargetType,
                                    TargetId = n.TargetId
                                })
                                .ToListAsync();
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int memberId)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.ReceiverMemberId == memberId);

            if (notification == null || notification.IsRead)
            {
                return false;
            }

            notification.IsRead = true;
            notification.ReadDate = System.DateTime.UtcNow;
            _context.Entry(notification).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteNotificationAsync(int notificationId, int memberId)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.ReceiverMemberId == memberId);

            if (notification == null)
            {
                return false;
            }

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> MarkAllAsReadAsync(int memberId)
        {
            var unreadNotifications = await _context.Notifications
                .Where(n => n.ReceiverMemberId == memberId && !n.IsRead)
                .ToListAsync();

            if (!unreadNotifications.Any())
            {
                return 0;
            }

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadDate = System.DateTime.UtcNow;
            }

            return await _context.SaveChangesAsync();
        }

        public async Task<int> GetUnreadCountAsync(int memberId)
        {
            return await _context.Notifications.CountAsync(n => n.ReceiverMemberId == memberId && !n.IsRead);
        }

        public async Task<bool> SendPushNotificationAsync(SendPushNotificationDto dto)
        {
            // TODO: 這裡應該整合實際的推播服務，例如 Firebase Cloud Messaging (FCM) 或其他第三方推播服務
            // 這裡僅為模擬發送，實際應用中需要根據推播服務的API進行呼叫

            System.Console.WriteLine($"模擬發送推播通知給會員 {dto.MemberId}: 標題='{dto.Title}', 內容='{dto.Body}'");

            var notification = new Notification
            {
                ReceiverMemberId = dto.MemberId,
                NotificationType = dto.Type,
                Title = dto.Title,
                Content = dto.Body,
                TargetType = dto.Type,
                TargetId = dto.TargetId,
                IsRead = false,
                IsPush = true,
                PushStatus = "Sent",
                Priority = 1,
                CreatedDate = System.DateTime.UtcNow
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResult<NotificationPreviewDto>> GetAllNotificationsAsync(PagingParameters pagingParameters)
        {
            var query = _context.Notifications.OrderByDescending(n => n.CreatedDate);

            var totalCount = await query.CountAsync();

            var items = await query.Skip((pagingParameters.PageNumber - 1) * pagingParameters.PageSize)
                                     .Take(pagingParameters.PageSize)
                                     .Select(n => new NotificationPreviewDto
                                     {
                                         NotificationId = n.NotificationId,
                                         Title = n.Title,
                                         Content = n.Content,
                                         CreatedDate = n.CreatedDate,
                                         IsRead = n.IsRead,
                                         TargetType = n.TargetType,
                                         TargetId = n.TargetId
                                     })
                                     .ToListAsync();

            return new PagedResult<NotificationPreviewDto>(items, totalCount, pagingParameters.PageNumber, pagingParameters.PageSize);
        }

        public async Task<bool> CreateNotificationAsync(int receiverMemberId, string notificationType, string title, string content, string targetType = null, int? targetId = null, int? senderMemberId = null, string senderType = "System")
        {
            try
            {
                System.Console.WriteLine($"開始創建通知 - 接收者ID: {receiverMemberId}, 類型: {notificationType}, 標題: {title}");
                
                var notification = new Notification
                {
                    ReceiverMemberId = receiverMemberId,
                    SenderMemberId = senderMemberId,
                    SenderType = senderType,
                    NotificationType = notificationType,
                    Title = title,
                    Content = content,
                    TargetType = targetType ?? notificationType,
                    TargetId = targetId,
                    IsRead = false,
                    IsPush = true,
                    IsEmail = false,
                    IsSms = false,
                    PushStatus = "Pending",
                    EmailStatus = "NotSent",
                    Smsstatus = "NotSent",
                    Priority = 1,
                    CreatedDate = System.DateTime.UtcNow
                };

                _context.Notifications.Add(notification);
                var result = await _context.SaveChangesAsync();
                
                System.Console.WriteLine($"通知創建成功 - 影響行數: {result}, 通知ID: {notification.NotificationId}");
                return true;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"創建通知失敗: {ex.Message}");
                System.Console.WriteLine($"詳細錯誤: {ex.StackTrace}");
                return false;
            }
        }
    }
}