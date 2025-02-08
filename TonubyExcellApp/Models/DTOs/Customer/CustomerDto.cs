using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.Customer
{
	public class CustomerDto
	{
		public string? Id { get; set; }
		public string FullName { get; set; }
		public string CompanyName { get; set; }
		public string Profession { get; set; }
		public string Country { get; set; }
		public string? ReferanceId { get; set; }
		public string ReferanceName { get; set; }
		public string PhoneNumber { get; set; }
		public string? Email { get; set; }
		public EnumStatus Status { get; set; }
		public double? Profit { get; set; } = 0;
		public double? Expense { get; set; } = 0;
		public string? Note { get; set; }
		public DateTime? CreatedTime { get; set; }
	}
}
