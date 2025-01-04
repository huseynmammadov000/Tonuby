namespace TonubyExcellApp.Models.DTOs.Checkout
{
	public class CheckoutRequestDto
	{
		public string? Id { get; set; } ı
		public string CompanyName { get; set; }

		public string CustomerName { get; set; }
		public string? CustomerId { get; set; }
		public string CustomerNumber { get; set; }

		public string? ProductId { get; set; }
		public string ProductName { get; set; }
		public string CategoryName { get; set; }

		public int? Gain { get; set; }
		public int? Expense { get; set; }
		public string? Note { get; set; }
		public DateTime? DateTime { get; set; } 
	}

}
