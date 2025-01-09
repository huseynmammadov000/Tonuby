namespace TonubyExcellApp.Models.Entities
{
	public class Checkout : BaseEntity
	{
		public string CompanyName { get; set; }
		public Customer Customer { get; set; }
		public string CustomerId { get; set; }
		public string CustomerNumber { get; set; }

		public Product Product { get; set; }
		public string ProductId { get; set; }

		public string CategoryName { get; set; }

		public decimal? Gain { get; set; } = 0; //Medaxil
		public decimal? Expense { get; set; } = 0; //Mexaric
		public DateTime? DateTime { get; set; }
		public string? Note { get; set; }  //qeyd

	}
}
