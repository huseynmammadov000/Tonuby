using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Transaction;

namespace TonubyExcellApp.Services.Transaction;

public interface ITransactionService
{
	Task<TransactionRequestDto> CreateTransactionAsync(TransactionRequestDto requestDto);
	Task<PaginatedListDto<TransactionRequestDto>> GetAllTransactionByCompanyAsync(
		string companyId,
		PaginationRequest paginationRequest,
		string customerName = null,
		string categoryName = null,
		string productName = null,
		string search = "all");
	Task<bool> DeleteTransactionAsync(string id);

	Task<CheckoutRequestDto> CreateCheckoutToTransactionAsync(CheckoutRequestDto requestDto);
	Task CheckTransaction(string transactionId);

	Task<TransactionReport> TransactionReportAsync(string companyId, string customerId, string categoryId);
}
