namespace TonubyExcellApp.Models.Entities
{
	public class CategoryCompany:BaseEntity
	{
		public string CategoryCompanyName { get; set; }
		public string? CompanyId { get; set; }
		public Company Company { get; set; }
		public decimal? CategoryGain { get; set; } = 0;
		public decimal? CategoryExpense { get; set; } = 0;
		public ICollection<DailySales> DailySales { get; set; } = new List<DailySales>();

	}
}
