using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Services.HomeServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class HomeController : ControllerBase
	{
		private readonly IHomeService _homeService;

		public HomeController(IHomeService homeService)
		{
			_homeService = homeService;
		}

		[HttpGet("income")]
		public async Task<IActionResult> GetIncome([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
		{
			try
			{
				var totalIncome = await _homeService.GetTotalIncomeAsync(startDate, endDate);
				return Ok(new { totalIncome });
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error: {ex.Message}");
			}
		}

		[HttpGet("expenses")]
		public async Task<IActionResult> GetExpenses([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
		{
			try
			{
				var totalExpenses = await _homeService.GetTotalExpenseAsync(startDate, endDate);
				return Ok(new { totalExpenses });
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error: {ex.Message}");
			}
		}
	}
}
