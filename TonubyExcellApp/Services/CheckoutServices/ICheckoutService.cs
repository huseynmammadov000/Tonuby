using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;



public interface ICheckoutService
{
	Task<CheckoutRequestDto> CreateCheckoutAsync(CheckoutRequestDto requestDto);
	Task<PaginatedListDto<CheckoutRequestDto>> GetAllCheckoutsByCompanyAsync(string companyId, PaginationRequest paginationRequest ,string customerName,string categoryName,string productName ,string search);
	Task<bool> DeleteCheckoutAsync(string id,string personalCompanyCategoryId);
}


