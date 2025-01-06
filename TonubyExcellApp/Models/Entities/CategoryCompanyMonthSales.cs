namespace TonubyExcellApp.Models.Entities
{
	public class CategoryCompanyMonthSales:BaseEntity
	{
		public string CategoryId { get; set; } // Foreign Key
		public CategoryCompany CategoryCompany { get; set; }

		public int Year { get; set; }
		public int Month { get; set; }
		public int Day { get; set; }
		public int SalesCount { get; set; }
	}
}
