using Lib.Net.Http.WebPush;
using Lib.Net.Http.WebPush.Authentication;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TonubyExcellApp.Configurations;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PushNotification;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Providers;

namespace TonubyExcellApp.Services.PushNotificationServices
{
    public class PushNotificationService(AppDbContext context, AppConfig config, IUserProvider provider) : IPushNotificationService
    {
        private readonly AppDbContext _context = context;
        private readonly AppConfig _config = config;
        private readonly IUserProvider _provider = provider;

        public async Task SendDailyMeetingNotifications()
        {
            // Get today's date
            var today = DateTime.UtcNow.Date;

            // Fetch today's meetings
            var meetings = await _context.Meetings
                .Include(m => m.Manager)
                    .ThenInclude(m => m.Subscriptions)
                .Where(m => m.Date.Date == today)
                .ToListAsync();

            foreach (var meeting in meetings)
            {
                if (meeting.Manager != null && meeting.Manager.Subscriptions.Any())
                {
                    var manager = meeting.Manager;

                    // Construct the notification message
                    string title = "Reminder";
                    string message = $"You have a meeting scheduled today: {meeting.Name}.";
                    // Send notification
                    await SendNotification(manager, title, message, $"user/all-meetings", "tonuby-meeting");
                }
            }
        }

        #region send
        public async Task SendNotification(User user, string title, string message, string url, string tag)
        {
            var notification = new Notification
            {
                Title = title,
                Content = message,
                Url = url,
                Date = DateTime.Now,
                UserId = user.Id
            };

            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();

            var notificationPayload = CreateNotificationPayload(title, message, url, tag);

            var pushClient = CreatePushServiceClient();

            await SendPushNotificationsAsync(user.Subscriptions, pushClient, notificationPayload);
        }

        private string CreateNotificationPayload(string title, string message, string url, string tag)
        {
            var notification = new
            {
                title,
                body = message,
                url,
                tag
            };

            return JsonSerializer.Serialize(notification);
        }

        private PushServiceClient CreatePushServiceClient()
        {
            return new PushServiceClient
            {
                DefaultAuthentication = new VapidAuthentication(_config.PublicKey, _config.PrivateKey)
                {
                    Subject = $"mailto:{_config.Email}"
                }
            };
            throw new Exception();
        }

        private async Task SendPushNotificationsAsync(IEnumerable<Subscription> subscriptions, PushServiceClient pushClient, string payload)
        {
            var pushMessage = new PushMessage(payload);

            foreach (var subscription in subscriptions)
            {
                var pushSubscription = CreatePushSubscription(subscription);

                var audience = subscription.EndPoint!.Contains("web.push.apple.com")
                    ? "https://web.push.apple.com"
                    : "https://fcm.googleapis.com";

                pushClient.DefaultAuthentication.GetVapidSchemeAuthenticationHeaderValueParameter(audience); // Set correct audience

                try
                {
                    await pushClient.RequestPushMessageDeliveryAsync(pushSubscription, pushMessage);
                }
                catch (PushServiceClientException ex)
                {
                    if (ex.StatusCode == System.Net.HttpStatusCode.Gone)
                        await RemoveInvalidSubscriptionAsync(subscription);
                    else throw;

                }
            }
        }

        private PushSubscription CreatePushSubscription(Subscription subscription)
        {
            var pushSubscription = new PushSubscription
            {
                Endpoint = subscription.EndPoint
            };

            pushSubscription.SetKey(PushEncryptionKeyName.P256DH, subscription.P256DH);
            pushSubscription.SetKey(PushEncryptionKeyName.Auth, subscription.Auth);

            return pushSubscription;

            throw new Exception();
        }

        private async Task RemoveInvalidSubscriptionAsync(Subscription subscription)
        {
            _context.Subscriptions.Remove(subscription);
            await _context.SaveChangesAsync();
        }
        #endregion

        public async Task<PaginatedListDto<GetNotificationResponse>> GetNotifications(PaginationRequest request)
        {

            var id = _provider.GetId();

            var query = _context.Notifications
                                            .Where(n => n.UserId == id)
                                            .OrderByDescending(n => n.Date)
                                            .AsQueryable();

            var totalItems = await query.CountAsync();
            var notifications = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var response = notifications.Select(p => new GetNotificationResponse()
            {
                Content = p.Content,
                Date = p.Date,
                Title = p.Title
            }).ToList();
            var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

            return new PaginatedListDto<GetNotificationResponse>(response, paginationMeta);
        }

        public async Task<string> Subscribe(SubscribeRequest request)
        {
            var userId = _provider.GetId();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new Exception("User not found");

            var existingSubscription = user.Subscriptions
                .FirstOrDefault(subs =>
                    subs.EndPoint == request.EndPoint &&
                    subs.Auth == request.Auth &&
                    subs.P256DH == request.P256DH);

            if (existingSubscription != null) return "Subscription already exists.";

            var newSubscription = new Subscription
            {
                EndPoint = request.EndPoint,
                Auth = request.Auth,
                P256DH = request.P256DH,
                UserId = userId
            };

            await _context.Subscriptions.AddAsync(newSubscription);
            await _context.SaveChangesAsync();

            return "Subscription successfully created.";
        }
    }
}
