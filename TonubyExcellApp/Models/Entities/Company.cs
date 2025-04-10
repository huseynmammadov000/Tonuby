namespace TonubyExcellApp.Models.Entities
{
	public class Company:BaseEntity
	{
		public string CompanyName { get; set; }
		public ICollection<PersonalCompanyCategory>? PersonalCompanyCategories { get; set; } = new List<PersonalCompanyCategory>();
		public ICollection<Checkout>? Checkouts { get; set; }  = new List<Checkout>();
		public double? TotalExpense { get; set; } = 0;
		public double? TotalIncome { get; set; } = 0;
		public double? TotalBalance { get; set; } = 0;

		public double? TotalReceivable { get; set; } = 0;
		public double? TotalPayable { get; set; } = 0;
		public double? TotalPayableReceivable { get; set; } = 0;
	}
}
