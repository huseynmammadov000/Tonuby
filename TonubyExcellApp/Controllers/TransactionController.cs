using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Transaction;
using TonubyExcellApp.Services.Transaction;

namespace TonubyExcellApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionController : ControllerBase
{
	private readonly ITransactionService _transactionService;

	public TransactionController(ITransactionService transactionService)
	{
		_transactionService = transactionService;
	}

	[HttpPost("create-transaction")]
	public async Task<IActionResult> CreateTransaction([FromBody] TransactionRequestDto request)
	{
		var createdTransaction = await _transactionService.CreateTransactionAsync(request);
		return Ok(createdTransaction);
	}



	[HttpGet("get-all-transactions")]
	public async Task<ActionResult<PaginatedListDto<TransactionRequestDto>>> GetAllCheckouts([FromQuery] string companyId, [FromQuery] PaginationRequest paginationRequest, [FromQuery] string customerName, [FromQuery] string categoryName, [FromQuery] string productName, [FromQuery] string search)
	{
		var transactions = await _transactionService.GetAllTransactionByCompanyAsync(companyId,paginationRequest,customerName,categoryName,productName,search);
		return Ok(transactions);
	}



	[HttpDelete("delete/{id}")]
	public async Task<IActionResult> DeleteCheckout(string id)
	{
		var result = await _transactionService.DeleteTransactionAsync(id);
		if (!result)
			return NotFound($"Checkout with ID {id} not found.");
		return NoContent();
	}

	[HttpGet("check-transaction")]
	public async Task<ActionResult> CheckTransaction(string transactionId)
	{
		await _transactionService.CheckTransaction(transactionId);

		return NoContent();
	}

	[HttpGet("get-report")]
	public async Task<ActionResult<TransactionReport>> TransactionReport([FromQuery] string companyId, [FromQuery] string customerId, [FromQuery] string categoryId)
	{
		var result = await _transactionService.TransactionReportAsync(companyId,customerId,categoryId);

		return Ok(result);
	}

	[HttpPost("create-checkout-to-transaction")]
	public async Task<IActionResult> CreateCheckoutToTransaction([FromBody] CheckoutRequestDto request)
	{
		var createdTransaction = await _transactionService.CreateCheckoutToTransactionAsync(request);
		return Ok(createdTransaction);
	}
}
