using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.Entities
{
	public class Customer : BaseEntity
	{
		public string FullName { get; set; }
		public string CompanyName { get; set; }
		public string? CompanyId { get; set; }
		public Company Company { get; set; }
		public string? Profession { get; set; }
		public string? Country { get; set; }
		public string? ReferanceId { get; set; }
		public Referance? Referance { get; set; }
		public string PhoneNumber { get; set; }
		public string? Email { get; set; }
		public EnumStatus? Status { get; set; }
		public double? Profit { get; set; }
		public double? Expense { get; set; }
		public string? Note { get; set; }

		public ICollection<Checkout>? Checkouts { get; set; }
		
	}
}
