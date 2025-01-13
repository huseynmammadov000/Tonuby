using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;



public interface ICheckoutService
{
	Task<CheckoutRequestDto> CreateCheckoutAsync(CheckoutRequestDto requestDto);
	Task<PaginatedListDto<CheckoutRequestDto>> GetAllCheckoutsByCompanyAsync(string companyId, PaginationRequest paginationRequest);
	//Task<CheckoutRequestDto> GetCheckoutByIdAsync(string id);
	//Task<CheckoutRequestDto> UpdateCheckoutAsync(string id, CheckoutRequestDto requestDto);
	Task<bool> DeleteCheckoutAsync(string id);
}


