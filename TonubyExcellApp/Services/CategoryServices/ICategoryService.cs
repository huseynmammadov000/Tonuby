using TonubyExcellApp.Models.DTOs.Category;

namespace TonubyExcellApp.Services.CategoryServices
{
	public interface ICategoryService
	{
		Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto);
		Task<List<CategoryDto>> GetAllCategoriesAsync();
		Task<CategoryDto> GetCategoryByIdAsync(string id);
		Task<CategoryDto> UpdateCategoryAsync(string id, CategoryDto categoryDto);
		Task<bool> DeleteCategoryAsync(string id);
		//Task<List<CategoryDto>> GetCategoryMonthlyReport(int year, int month);
	}
}
