namespace TonubyExcellApp.Models.DTOs.PushNotification
{
	public class GetNotificationResponse
	{
		public string Title { get; set; } = string.Empty;
		public string Content { get; set; } = string.Empty;
		public DateTime Date { get; set; }
	}

}
