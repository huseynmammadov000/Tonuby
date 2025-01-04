namespace TonubyExcellApp.Models.Entities
{
	public class Product : BaseEntity
	{
		public string Name { get; set; }
		public string? CategoryId { get; set; }
		public Category? Category { get; set; }
		public ICollection<Checkout>? Checkouts { get; set; }

	}
}
