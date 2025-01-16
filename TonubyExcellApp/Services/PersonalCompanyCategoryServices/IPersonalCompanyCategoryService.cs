using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;

namespace TonubyExcellApp.Services.PersonalCompanyCategoryServices
{
	public interface IPersonalCompanyCategoryService
	{
		Task<PersonalCompanyCategoryDto> CreatePersonalCompanyCategoryAsync(PersonalCompanyCategoryDto personalCompanyCategoryDto);
		Task<List<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesAsync();
		Task<PaginatedListDto<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesPaginationAsync(PaginationRequest paginationRequest);
		//Task<PersonalCompanyCategoryDto> GetPersonalCompanyCategoryByIdAsync(string id);
		Task<UpdatePersonalCompanyCategoryDto> UpdatePersonalCompanyCategoryAsync(string id, UpdatePersonalCompanyCategoryDto PersonalCompanyCategoryDto);
		Task<bool> DeletePersonalCompanyCategoryAsync(string id);
		Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoriesByCompanyIdAsync(string companyId);
		Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyReport(string companyId, int year, int month);
		Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyIncomeAndExpenseAsync(string companyId, int year, int month);
		Task<List<PersonalCompanyCategoryDto>> GetDailySalesByCategoriesAsync(string companyId, DateTime startDate, DateTime endDate);
		Task<IEnumerable<CategorySummary>> GetCategorySummaryAsync(string companyId, DateTime startDate, DateTime endDate);
		//Task<List<ProductDto>> GetProductsByPersonalCompanyCategoryAsync(string categoryCompanyId);
		//Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryReport(int year, int month);
		//Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyIncomeAndExpense(int year, int month);
	}
}
