namespace TonubyExcellApp.Models.Entities
{
	public class CategoryCompany:BaseEntity
	{
		public string CategoryCompanyName { get; set; }
		public string? CompanyId { get; set; }
		public Company Company { get; set; }
		public double? CategoryGain { get; set; } = 0;
		public double? CategoryExpense { get; set; } = 0;
		//public ICollection<CategoryCompanyMonthSales> CategoryCompanyMonthSales { get; set; }
		public ICollection<DailySales> DailySales { get; set; } = new List<DailySales>();

	}
}
