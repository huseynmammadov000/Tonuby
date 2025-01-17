using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
using TonubyExcellApp.Services.PersonalCompanyCategoryServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class PersonalCompanyCategoryController : ControllerBase
	{
		private readonly IPersonalCompanyCategoryService _service;

		public PersonalCompanyCategoryController(IPersonalCompanyCategoryService service)
		{
			_service = service;
		}

		// 1. Create a new PersonalCompanyCategory
		[HttpPost("add-category")]
		public async Task<IActionResult> CreatePersonalCompanyCategory([FromBody] PersonalCompanyCategoryDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}


			var createdCategory = await _service.CreatePersonalCompanyCategoryAsync(dto);
			return Ok(createdCategory);
		}

		[HttpGet("get-all-paginated-personal-company-categories")]
		public async Task<IActionResult> GetAllPersonalCompanyCategoryWithPagination([FromQuery] PaginationRequest paginationRequest)
		{
			var result = await _service.GetAllPersonalCompanyCategoriesPaginationAsync(paginationRequest);
			return Ok(result);
		}

		[HttpGet("get-all-personal-company-categories")]
		public async Task<IActionResult> GetAllPersonalCompanyCategory()
		{
			var result = await _service.GetAllPersonalCompanyCategoriesAsync();
			return Ok(result);
		}

		[HttpPut("update-personal-company-category/{id}")]
		public async Task<IActionResult> UpdatePersonalCompanyCategory(
		  string id,
		  [FromBody] UpdatePersonalCompanyCategoryDto personalCompanyCategoryDto)
		{
			if (personalCompanyCategoryDto == null)
				return BadRequest("Güncelleme verileri boş olamaz.");

			try
			{
				var updatedCategory = await _service.UpdatePersonalCompanyCategoryAsync(id, personalCompanyCategoryDto);
				return Ok(updatedCategory);
			}
			catch (KeyNotFoundException ex)
			{
				return NotFound(ex.Message);
			}
			catch (System.Exception ex)
			{
				return StatusCode(500, $"Bir hata oluştu: {ex.Message}");
			}
		}

		[HttpDelete("delete/{id}")]
		public async Task<IActionResult> DeletePersonalCompanyCategory(string id)
		{
			try
			{
				var isDeleted = await _service.DeletePersonalCompanyCategoryAsync(id);

				if (isDeleted)
				{
					
					return NoContent();
				}

				return BadRequest("Kategori silinemedi.");
			}
			catch (KeyNotFoundException ex)
			{
				return NotFound(ex.Message);
			}
			catch (Exception ex)
			{
				
				return StatusCode(500, $"Sunucu hatası: {ex.Message}");
			}
		}


		[HttpGet("company/{companyId}")]
		public async Task<IActionResult> GetPersonalCompanyCategoriesByCompanyId(string companyId)
		{
			var categories = await _service.GetPersonalCompanyCategoriesByCompanyIdAsync(companyId);

			if (categories == null || !categories.Any())
				return NotFound("No categories found for the specified company.");

			return Ok(categories);
		}
		[HttpGet("get-daily-sales-by-categories-by-date")]
		public async Task<IActionResult> GetDailySalesByCategoriesByDate([FromQuery]string companyId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
		{
			var result = await _service.GetDailySalesByCategoriesAsync(companyId, startDate, endDate);

			

			return Ok(result);
		}


		[HttpGet("get-category-summary")]
		public async Task<IActionResult> GetCategorySummary(string companyId, DateTime startDate, DateTime endDate)
		{
			var summary = await _service.GetCategorySummaryAsync(companyId, startDate, endDate);

			return Ok(summary);
		}

	}
}
