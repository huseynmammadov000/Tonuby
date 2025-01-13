namespace TonubyExcellApp.Models.Entities
{
	public class MoneyStorage:BaseEntity
	{
		public string StorageName { get; set; }

		public double Amount { get; set; }
		public string CompanyId { get; set; } // Şirket ile ilişkilendirme
		public virtual Company Company
		{
			get; set;
		}


		public string UserId { get; set; }

		virtual public User User { get; set; }
	}
}
