using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;

namespace TonubyExcellApp.Services.PersonalCompanyCategoryServices
{
	public interface IPersonalCompanyCategoryService
	{
		Task<PersonalCompanyCategoryDto> CreatePersonalCompanyCategoryAsync(PersonalCompanyCategoryDto personalCompanyCategoryDto);
		Task<List<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesAsync();
		Task<PaginatedListDto<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesPaginationAsync(PaginationRequest paginationRequest);
		Task<UpdatePersonalCompanyCategoryDto> UpdatePersonalCompanyCategoryAsync(string id, UpdatePersonalCompanyCategoryDto PersonalCompanyCategoryDto);
		Task<bool> DeletePersonalCompanyCategoryAsync(string id);
		Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoriesByCompanyIdAsync(string companyId);
		Task<List<PersonalCompanyCategoryDto>> GetDailySalesByCategoriesAsync(string companyId, DateTime startDate, DateTime endDate);
		Task<IEnumerable<CategorySummary>> GetCategorySummaryAsync(string companyId, DateTime startDate, DateTime endDate);
	
	}
}
