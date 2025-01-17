using TonubyExcellApp.Models.DTOs.Category;

namespace TonubyExcellApp.Models.DTOs.PersonalCompanyCategory
{
	public class PersonalCompanyCategoryDto
	{
		public string? Id { get; set; } 
		public string PersonalCompanyCategoryName { get; set; } 
		public decimal? PersonalCompanyCategoryGain { get; set; } = 0; 
		public decimal? PersonalCompanyCategoryExpense { get; set; } = 0; 
		public string? CompanyId { get; set; } 
		public string? CompanyName { get; set; } 
		public decimal? Total => (PersonalCompanyCategoryGain ?? 0) - (PersonalCompanyCategoryExpense ?? 0);
		public List<DailySalesDto>? DailySales { get; set; } 

		
		public string? Description { get; set; } 
		public DateTime? CreatedDate { get; set; } 
	}
}
