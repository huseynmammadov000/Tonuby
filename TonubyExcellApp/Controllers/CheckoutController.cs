using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	//[Authorize]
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
		public async Task<ActionResult<PaginatedListDto<CheckoutRequestDto>>> GetAllCheckouts([FromQuery] string companyId, PaginationRequest paginationRequest)
		{
			var checkouts = await _checkoutService.GetAllCheckoutsByCompanyAsync(companyId,paginationRequest);
			return Ok(checkouts);
		}

		//[HttpGet("get-checkout/{id}")]
		//public async Task<IActionResult> GetCheckoutById(string id)
		//{
		//	var checkout = await _checkoutService.GetCheckoutByIdAsync(id);
		//	if (checkout == null)
		//		return NotFound($"Checkout with ID {id} not found.");
		//	return Ok(checkout);
		//}

		//[HttpPut("update-checkout/{id}")]
		//public async Task<IActionResult> UpdateCheckout(string id, [FromBody] CheckoutRequestDto request)
		//{
		//	var updatedCheckout = await _checkoutService.UpdateCheckoutAsync(id, request);
		//	return Ok(updatedCheckout);
		//}

		[HttpDelete("delete/{id}")]
		public async Task<IActionResult> DeleteCheckout(string id)
		{
			var result = await _checkoutService.DeleteCheckoutAsync(id);
			if (!result)
				return NotFound($"Checkout with ID {id} not found.");
			return NoContent();
		}
	}
}
