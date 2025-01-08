namespace TonubyExcellApp.Models.Entities
{
	public class Debt : BaseEntity
	{
		public string DebtorName { get; set; }
		public double DebtorAmount { get; set; }
		public string UserId { get; set; }
	  virtual public User User { get; set; }
	}
}
