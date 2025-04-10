using TonubyExcellApp.Models.DTOs.Customer;

namespace TonubyExcellApp.Models.DTOs.Company
{
	public class CompanyDto
	{
		public string? Id { get; set; } 
		public string CompanyName { get; set; } 
		public List<string>? PersonalCompanyCategoryNames { get; set; }
		public double? TotalIncome { get; set; } = 0;
		 public double? TotalExpense { get; set; } = 0;
		public double? TotalBalance { get; set; } = 0; 

		public double? TotalReceivable { get; set; } = 0;
		public double? TotalPayable { get; set; } = 0;
		public double? TotalPayableReceivable { get; set; } = 0;
	}
}
