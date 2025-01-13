namespace TonubyExcellApp.Models.Entities
{
	public class Company:BaseEntity
	{
		public string CompanyName { get; set; }
		public ICollection<PersonalCompanyCategory>? PersonalCompanyCategories { get; set; } = new List<PersonalCompanyCategory>();
		public ICollection<Checkout>? Checkouts { get; set; }  = new List<Checkout>();
		public double? TotalBalance { get; set; } = 0;
	}
}
