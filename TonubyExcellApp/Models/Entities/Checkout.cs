namespace TonubyExcellApp.Models.Entities
{
	public class Checkout : BaseEntity
	{
		public Customer Customer { get; set; }
		public string CustomerId { get; set; }
		public string? CustomerCompanyName { get; set; }

		public Product Product { get; set; }
		public string ProductId { get; set; }

		public Company Company { get; set; }
		public string CompanyId { get; set; }

		public string PersonalCompanyCategoryId { get; set; } 
		public PersonalCompanyCategory PersonalCompanyCategory { get; set; }

		public decimal? Gain { get; set; } = 0; //Medaxil
		public decimal? Expense { get; set; } = 0; //Mexaric
		public DateTime? DateTime { get; set; }
		public string? Note { get; set; }  //qeyd

	}
}
