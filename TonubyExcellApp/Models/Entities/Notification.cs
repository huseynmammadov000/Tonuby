namespace TonubyExcellApp.Models.Entities
{
	public class Notification : BaseEntity
	{
		public string Title { get; set; } = null!;
		public string Content { get; set; } = null!;
		public DateTime Date { get; set; }
		public string? Url { get; set; }
		public string UserId { get; set; } = null!;
		public User User { get; set; } = null!;
	}
}
