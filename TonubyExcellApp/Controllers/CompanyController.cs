using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.MoneyTransferData;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Services.CompanyServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	//[Authorize]
	public class CompanyController : ControllerBase
	{
		private readonly ICompanyService _companyService;

		public CompanyController(ICompanyService companyService)
		{
			_companyService = companyService;
		}

		// Add a new company
		[HttpPost("add-company")]
		public async Task<IActionResult> AddCompany([FromBody] CompanyDto companyDto)
		{
			if (companyDto == null || string.IsNullOrWhiteSpace(companyDto.CompanyName))
			{
				return BadRequest("Şirket adi boş ola bilmez.");
			}

			var result = await _companyService.AddCompanyAsync(companyDto);
			return Ok(result);
		}

		[HttpPost("money-transfer")]
		public async Task<IActionResult> MoneyTransfer([FromBody] MoneyTransferDto moneyTransferDto)
		{
			try
			{


				var result =  await _companyService.MoneyTransferAsync(moneyTransferDto);
				return Ok(result);
			}
			catch (Exception ex)
			{
				return Ok(ex.Message);
			}
		}

		[HttpGet("get-money-transfers")]
		public async Task<IActionResult> GetMoneyTransfers([FromQuery]string companyId, [FromQuery] PaginationRequest paginationRequest)
		{
			var result = await _companyService.GetMoneyTransferDatas(companyId,paginationRequest);

			return Ok(result);
		}

		[HttpGet("get-money-transfers-by-date")]
		public async Task<IActionResult> GetMoneyTransfersByDaTE([FromQuery] string companyId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] PaginationRequest paginationRequest)
		{
			var result = await _companyService.GetMoneyTransferDataByDateRangeAsync(companyId, startDate, endDate, paginationRequest);

			return Ok(result);
		}



		// Get all companies
		[HttpGet("get-all-companies")]
		public async Task<IActionResult> GetAllCompanies()
		{
			var result = await _companyService.GetAllCompaniesAsync();
			return Ok(result);
		}


		// Get company by ID
		[HttpGet("get/{id}")]
		public async Task<IActionResult> GetCompanyById(string id)
		{
			var result = await _companyService.GetCompanyByIdAsync(id);
			return Ok(result);
		}

		// Update company name
		[HttpPut("update-company/{companyId}")]
		public async Task<IActionResult> UpdateCompany(string companyId, [FromBody] CompanyDto companyDto)
		{
			if (string.IsNullOrWhiteSpace(companyId))
			{
				return BadRequest("Geçerli bir şirket ID'si belirtmelisiniz.");
			}

			if (companyDto == null || string.IsNullOrWhiteSpace(companyDto.CompanyName))
			{
				return BadRequest("Şirket bilgileri geçersiz.");
			}

			try
			{
				var result = await _companyService.UpdateCompanyAsync(companyId, companyDto);
				return Ok(result);
			}
			catch (KeyNotFoundException ex)
			{
				return NotFound(ex.Message);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Bir hata oluştu: {ex.Message}");
			}
		}


		// Delete company
		[HttpDelete("delete/{id}")]
		public async Task<IActionResult> DeleteCompany(string id)
		{
			await _companyService.DeleteCompanyAsync(id);
			return NoContent();
		}



		// Get all companies with pagination
		[HttpGet("get-all-paginated-companies")]
		public async Task<IActionResult> GetAllCompaniesWithPagination([FromQuery] PaginationRequest paginationRequest)
		{
			var result = await _companyService.GetAllCompaniesPaginationAsync(paginationRequest);
			return Ok(result);
		}

		[HttpGet("get-all-personal-company-categories-by-company")]
		public async Task<IActionResult> GetAllPersonalCompanyCategoriesByCompany([FromQuery] string companyId)
		{
			var result = await _companyService.GetAllPersonalCompanyCategoriesByCompany(companyId);
			return Ok(result);
		}

	}
}
