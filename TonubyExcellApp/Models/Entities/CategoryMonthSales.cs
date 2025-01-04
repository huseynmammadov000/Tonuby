namespace TonubyExcellApp.Models.Entities
{
	public class CategoryMonthlySales
	{
		public string Id { get; set; } = Guid.NewGuid().ToString(); // Primary Key
		public string CategoryId { get; set; } // Foreign Key
		public Category Category { get; set; }

		public int Year { get; set; }
		public int Month { get; set; } 
		public int Day { get; set; } 
		public int SalesCount { get; set; } 
	}

}
