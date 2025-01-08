namespace TonubyExcellApp.Models.DTOs.PushNotification
{
	public class NotificationDTO
	{
		public string Title { get; set; } = string.Empty;
		public string Content { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
	}

}
