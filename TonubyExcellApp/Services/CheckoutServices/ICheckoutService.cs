using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;



public interface ICheckoutService
{
	Task<CheckoutRequestDto> CreateCheckoutAsync(CheckoutRequestDto requestDto);
	Task<PaginatedListDto<CheckoutRequestDto>> GetAllCheckoutsByCompanyAsync(string companyId, PaginationRequest paginationRequest);
	Task<bool> DeleteCheckoutAsync(string id,string personalCompanyCategoryId);
}


