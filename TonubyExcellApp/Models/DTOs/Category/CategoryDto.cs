using System.Linq;
using TonubyExcellApp.Models.DTOs.Product;

namespace TonubyExcellApp.Models.DTOs.Category
{
	public class CategoryDto
	{
		public string? Id { get; set; } 
		public string CategoryName { get; set; } 
		public decimal? CategoryGain { get; set; } = 0;
		public decimal? CategoryExpense { get; set; } = 0;

		public decimal? Total => (CategoryGain ?? 0) - (CategoryExpense ?? 0);

		public List<DailySalesDto>? DailySales { get; set; }
		public List<ProductDto>? Products { get; set; }

	}
	
}
