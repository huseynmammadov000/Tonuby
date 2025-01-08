using Hangfire;

namespace TonubyExcellApp.Managers.BackgroundJobManager
{
	public class HangfireScheduler(PushNotificationJob pushNotificationJob)
	{
		private readonly PushNotificationJob _pushNotificationJob = pushNotificationJob;

		public void ScheduleJobs()
		{
			RecurringJob.AddOrUpdate(
				"daily-meeting-notifications",
				() => _pushNotificationJob.SendDailyMeetingNotifications(),
				Cron.Daily(4)
			);
		}
	}
}
