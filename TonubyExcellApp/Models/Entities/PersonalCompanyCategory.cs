namespace TonubyExcellApp.Models.Entities
{
	public class PersonalCompanyCategory:BaseEntity
	{
		public string PersonalCompanyCategoryName { get; set; }
		public decimal? PersonalCompanyCategoryGain { get; set; } = 0;
		public decimal? PersonalCompanyCategoryExpense { get; set; } = 0;

		public double? PersonalCompanyCategoryReceiveable { get; set; } = 0;
		public double? PersonalCompanyCategoryPayable { get; set; } = 0;


		public string? CompanyId { get; set; }
		public  Company? Company { get; set; }
		public ICollection<Product> Products { get; set; } = new List<Product>();
		public ICollection<DailySales> DailySales { get; set; } = new List<DailySales>();
		public ICollection<Checkout>? Checkouts { get; set; } = new List<Checkout>();

	}
}
