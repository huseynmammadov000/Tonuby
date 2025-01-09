using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.Product;

namespace TonubyExcellApp.Models.DTOs.CategoryCompany
{
	public class CategoryCompanyDto
	{
		public string? Id { get; set; }
		public string CategoryCompanyName { get; set; }
		public decimal? CategoryCompanyGain { get; set; } = 0;
		public decimal? CategoryCompanyExpense { get; set; } = 0;
		public string CompanyId { get; set; }

		public string CompanyName { get; set; }
		public decimal? Total => (CategoryCompanyGain ?? 0) - (CategoryCompanyExpense ?? 0);

		public List<DailySalesDto>? DailySales { get; set; }
	}
}
