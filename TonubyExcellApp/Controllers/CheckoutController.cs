using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CheckoutController : ControllerBase
	{
		private readonly ICheckoutService _checkoutService;

		public CheckoutController(ICheckoutService checkoutService)
		{
			_checkoutService = checkoutService;
		}

		[HttpPost("create-checkout")]
		public async Task<IActionResult> CreateCheckout([FromBody] CheckoutRequestDto request)
		{
			var createdCheckout = await _checkoutService.CreateCheckoutAsync(request);
			return Ok(createdCheckout);
		}



		[HttpGet("get-all-checkouts")]
		public async Task<ActionResult<PaginatedListDto<CheckoutRequestDto>>> GetAllCheckouts([FromQuery] string companyId, [FromQuery] PaginationRequest paginationRequest, [FromQuery] string customerName, [FromQuery] string categoryName, [FromQuery] string productName, [FromQuery] string search)
		{
			var checkouts = await _checkoutService.GetAllCheckoutsByCompanyAsync(companyId,paginationRequest,customerName,categoryName,productName,search);
			return Ok(checkouts);
		}

		

		[HttpDelete("delete/{id}/{personalCompanyCategoryId}")]
		public async Task<IActionResult> DeleteCheckout(string id,string personalCompanyCategoryId)
		{
			var result = await _checkoutService.DeleteCheckoutAsync(id,personalCompanyCategoryId);
			if (!result)
				return NotFound($"Checkout with ID {id} not found.");
			return NoContent();
		}
	}
}
