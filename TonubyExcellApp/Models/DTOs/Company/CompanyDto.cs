using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Customer;

namespace TonubyExcellApp.Models.DTOs.Company
{
	public class CompanyDto
	{
		public string? Id { get; set; } // Company ID
		public string CompanyName { get; set; } // Şirket adı
		public List<string>? PersonalCompanyCategoryNames { get; set; }
		public double? TotalIncome { get; set; }
		 public double? TotalExpense { get; set; }
		public double? TotalBalance { get; set; }

	}
}
