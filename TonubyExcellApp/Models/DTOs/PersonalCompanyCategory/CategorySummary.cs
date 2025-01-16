namespace TonubyExcellApp.Models.DTOs.PersonalCompanyCategory
{
	public class CategorySummary
	{
		public string CategoryId { get; set; }
		public string CategoryName { get; set; }
		public double TotalGain { get; set; }
		public double TotalExpense { get; set; }
		public double NetProfit { get; set; }
		public int TotalSales { get; set; }
	}
}
