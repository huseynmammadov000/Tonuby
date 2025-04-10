namespace TonubyExcellApp.Models.Entities
{
	public class Product : BaseEntity
	{
		public string Name { get; set; }
		public string? PersonalCompanyCategoryId { get; set; }
		public PersonalCompanyCategory? PersonalCompanyCategory { get; set; }
		public ICollection<Checkout>? Checkouts { get; set; } = new List<Checkout>();
		public double? Expense { get; set; } = 0;
		public double? Gain { get; set; } = 0;

		public bool IsTransaction { get; set; } = false;

	}
}
