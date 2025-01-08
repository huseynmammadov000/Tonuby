namespace TonubyExcellApp.Models.Entities
{
	public class Subscription : BaseEntity
	{
		public string EndPoint { get; set; } = null!;
		public string P256DH { get; set; } = null!;
		public string Auth { get; set; } = null!;
		public string UserId { get; set; } = null!;
		public User User { get; set; } = null!;
	}
}
