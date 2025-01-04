namespace TonubyExcellApp.Models.Entities
{
	public class Category : BaseEntity
	{
		public string CategoryName { get; set; }
		public double? CategoryGain { get; set; } = 0;
		public double? CategoryExpense { get; set; } = 0;
		public ICollection<CategoryMonthlySales> MonthlySales { get; set; }
		public ICollection<Product>? Products { get; set; } 

	}
}
