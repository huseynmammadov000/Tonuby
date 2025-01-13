using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Services.CategoryCompanyServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CategoryCompanyController : ControllerBase
	{
		private readonly ICategoryCompanyService _categoryCompanyService;

		public CategoryCompanyController(ICategoryCompanyService categoryCompanyService)
		{
			_categoryCompanyService = categoryCompanyService;
		}

		// Create a new CategoryCompany
		[HttpPost("create-category-company")]
		public async Task<IActionResult> CreateCategoryCompany([FromBody] CategoryCompanyDto categoryCompanyDto)
		{
			try
			{
				var createdCategoryCompany = await _categoryCompanyService.CreateCategoryCompanyAsync(categoryCompanyDto);
				return Ok(createdCategoryCompany);
			}
			catch (Exception ex)
			{
				return BadRequest(new { Message = ex.Message });
			}
		}

		// Get all CategoryCompanies
		[HttpGet("get-all-category-companies")]
		public async Task<IActionResult> GetAllCategoryCompanies()
		{
			var categoryCompanies = await _categoryCompanyService.GetAllCategoryCompaniesAsync();
			return Ok(categoryCompanies);
		}

		// Get CategoryCompany by ID
		//[HttpGet("get-category-company/{id}")]
		//public async Task<IActionResult> GetCategoryCompanyById(string id)
		//{
		//	var categoryCompany = await _categoryCompanyService.GetCategoryCompanyByIdAsync(id);

		//	if (categoryCompany == null)
		//		return NotFound(new { Message = "CategoryCompany not found." });

		//	return Ok(categoryCompany);
		//}

		// Update a CategoryCompany
		[HttpPut("update-category-company/{id}")]
		public async Task<IActionResult> UpdateCategoryCompany(string id, [FromBody] CategoryCompanyDto categoryCompanyDto)
		{
			try
			{
				var updatedCategoryCompany = await _categoryCompanyService.UpdateCategoryCompanyAsync(id, categoryCompanyDto);
				return Ok(updatedCategoryCompany);
			}
			catch (Exception ex)
			{
				return BadRequest(new { Message = ex.Message });
			}
		}

		// Delete a CategoryCompany
		[HttpDelete("delete-category-company/{id}")]
		public async Task<IActionResult> DeleteCategoryCompany(string id)
		{
			try
			{
				var isDeleted = await _categoryCompanyService.DeleteCategoryCompanyAsync(id);

				if (!isDeleted)
					return NotFound(new { Message = "CategoryCompany not found." });

				return Ok(new { Message = "CategoryCompany deleted successfully." });
			}
			catch (Exception ex)
			{
				return BadRequest(new { Message = ex.Message });
			}
		}

		// Get products by CategoryCompany ID
		//[HttpGet("get-products-by-category-company/{categoryCompanyId}")]
		//public async Task<IActionResult> GetProductsByCategoryCompanyId(string categoryCompanyId)
		//{
		//	var products = await _categoryCompanyService.GetProductsByCategoryCompanyIdAsync(categoryCompanyId);
		//	return Ok(products);
		//}

		// Get monthly report for CategoryCompany
		//[HttpGet("get-category-company-monthly-report")]
		//public async Task<IActionResult> GetCategoryCompanyMonthlyReport([FromQuery] int year, [FromQuery] int month)
		//{
		//	var report = await _categoryCompanyService.GetCategoryCompanyMonthlyReport(year, month);
		//	return Ok(report);
		//}

		//[HttpGet("monthly-income-and-expense")]
		//public async Task<IActionResult> GetMonthlyIncomeAndExpense([FromQuery] int year, [FromQuery] int month)
		//{
		//	var result = await _categoryCompanyService.GetCategoryMonthlyIncomeAndExpense(year, month);
		//	return Ok(result);
		//}
	}
}
