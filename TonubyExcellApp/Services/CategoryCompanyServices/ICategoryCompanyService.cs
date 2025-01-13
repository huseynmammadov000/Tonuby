using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Product;

namespace TonubyExcellApp.Services.CategoryCompanyServices
{
	public interface ICategoryCompanyService
	{
		Task<CategoryCompanyDto> CreateCategoryCompanyAsync(CategoryCompanyDto categoryCompanyDto);
		Task<List<CategoryCompanyDto>> GetAllCategoryCompaniesAsync();
		//Task<CategoryCompanyDto> GetCategoryCompanyByIdAsync(string id);
		Task<CategoryCompanyDto> UpdateCategoryCompanyAsync(string id, CategoryCompanyDto categoryCompanyDto);
		Task<bool> DeleteCategoryCompanyAsync(string id);
		//Task<List<ProductDto>> GetProductsByCategoryCompanyIdAsync(string categoryCompanyId);
		//Task<List<CategoryCompanyDto>> GetCategoryCompanyMonthlyReport(int year, int month);
		//Task<List<CategoryCompanyDto>> GetCategoryMonthlyIncomeAndExpense(int year, int month);

	}
}
