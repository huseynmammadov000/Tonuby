namespace TonubyExcellApp.Models.DTOs.PushNotification
{
	public class SubscribeRequest
	{
		public string EndPoint { get; set; } = null!;
		public string P256DH { get; set; } = null!;
		public string Auth { get; set; } = null!;
	}

}
