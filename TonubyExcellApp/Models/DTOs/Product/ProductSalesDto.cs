namespace TonubyExcellApp.Models.DTOs.Product
{
	public class ProductSalesDto
	{
		public string ProductName { get; set; }
		public string ProductCategoryId { get; set; }
		public int SalesCount { get; set; }
		public double TotalGain { get; set; }
		public double TotalExpense { get; set; }


	}
}
