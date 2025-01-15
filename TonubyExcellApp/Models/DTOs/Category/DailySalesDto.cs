namespace TonubyExcellApp.Models.DTOs.Category
{
	public class DailySalesDto
	{
		public string Id { get; set; }
		public DateTime Date { get; set; } 
		public int SalesCount { get; set; } 
		public double TotalGain { get; set; } 
		public double TotalExpense { get; set; }

	}
}
