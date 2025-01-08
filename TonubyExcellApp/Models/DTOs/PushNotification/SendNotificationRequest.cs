namespace TonubyExcellApp.Models.DTOs.PushNotification
{
	public class SendNotificationRequest
	{
		public string Title { get; set; } = null!;
		public string Message { get; set; } = null!;
		public DateTime StartDate { get; set; }
	}

}
