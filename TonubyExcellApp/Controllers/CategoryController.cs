using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Services.CategoryServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CategoryController : ControllerBase
	{
		private readonly ICategoryService _categoryService;

		public CategoryController(ICategoryService categoryService)
		{
			_categoryService = categoryService;
		}

		[HttpPost("create-category")]
		public async Task<IActionResult> CreateCategory([FromBody] CategoryDto categoryDto)
		{
			var createdCategory = await _categoryService.CreateCategoryAsync(categoryDto);
			return Ok(createdCategory);
		}
		[HttpGet("get-category-monthly-report")]
		//public async Task<IActionResult> GetCategoryMonthlyReport(int year, int month)
		//{
		//	try
		//	{
		//		var report = await _categoryService.GetCategoryMonthlyReport(year, month);
		//		return Ok(report);
		//	}
		//	catch (Exception ex)
		//	{
		//		return StatusCode(500, $"Internal server error: {ex.Message}");
		//	}
		//}

		[HttpGet("get-all-categories")]
		public async Task<IActionResult> GetAllCategories()
		{
			var categories = await _categoryService.GetAllCategoriesAsync();
			return Ok(categories);
		}

		[HttpGet("get-category{id}")]
		public async Task<IActionResult> GetCategoryById(string id)
		{
			var category = await _categoryService.GetCategoryByIdAsync(id);
			if (category == null)
				return NotFound($"Category with ID {id} not found.");
			return Ok(category);
		}

		[HttpPut("update-category{id}")]
		public async Task<IActionResult> UpdateCategory(string id, [FromBody] CategoryDto categoryDto)
		{
			var updatedCategory = await _categoryService.UpdateCategoryAsync(id, categoryDto);
			return Ok(updatedCategory);
		}

		[HttpDelete("delete-category{id}")]
		public async Task<IActionResult> DeleteCategory(string id)
		{
			var result = await _categoryService.DeleteCategoryAsync(id);
			if (!result)
				return NotFound($"Category with ID {id} not found.");
			return NoContent();
		}
	}
}
