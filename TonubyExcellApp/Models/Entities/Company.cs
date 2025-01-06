namespace TonubyExcellApp.Models.Entities
{
	public class Company:BaseEntity
	{
		public string CompanyName { get; set; }
		public ICollection<Customer>? Customers { get; set; }  = new List<Customer>();
		public ICollection<CategoryCompany>? CategoryCompanies { get; set; } = new List<CategoryCompany>();
	}
}
