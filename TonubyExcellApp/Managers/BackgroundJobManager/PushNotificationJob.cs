using TonubyExcellApp.Services.PushNotificationServices;

namespace TonubyExcellApp.Managers.BackgroundJobManager
{

	public class PushNotificationJob(IPushNotificationService pushNotificationService)
	{
		private readonly IPushNotificationService _pushNotificationService = pushNotificationService;

		public Task SendDailyMeetingNotifications()
		{
			return _pushNotificationService.SendDailyMeetingNotifications();
		}
	}

}
