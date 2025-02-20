namespace TonubyExcellApp.Models.Entities
{
	public class DailySales:BaseEntity
	{
		public DateTime Date { get; set; } 
		public int SalesCount { get; set; }
		public double TotalGain { get; set; } 
		public double TotalExpense { get; set; } 
		public string PersonalCompanyCategoryId { get; set; }
		public PersonalCompanyCategory PersonalCompanyCategory { get; set; }
		public List<string> CheckoutIds { get; set; } = new List<string>();
	}
}
