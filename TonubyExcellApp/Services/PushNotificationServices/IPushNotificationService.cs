using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PushNotification;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.PushNotificationServices
{

	public interface IPushNotificationService
	{
		Task<PaginatedListDto<GetNotificationResponse>> GetNotifications(PaginationRequest request);
		Task SendNotification(User user, string title, string message, string url, string tag);
		Task SendDailyMeetingNotifications();
        Task<string> Subscribe(SubscribeRequest request);
    }
}
