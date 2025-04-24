using TonubyExcellApp.Models.DTOs.CommonDTOs;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;

namespace TonubyExcellApp.Services.CustomerServices
{
	public interface ICustomerService
	{
		Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto);
		Task<PaginatedListDto<CustomerDto>> GetAllCustomersPaginationAsync(PaginationRequest paginationRequest);
		Task<List<CustomerDto>> GetAllCustomersAsync();
		Task<CustomerDto> GetCustomerByIdAsync(string id);
		Task<List<CustomerDto>> GetAllDebtorCustomersAsync(string companyId);
		Task<CustomerDto> UpdateCustomerAsync(string id, CustomerDto customerDto);
		Task<List<SearchResponse>> Search(string? searchTerm);
		Task<List<ReferanceDto>> GetAllReferanceAsync();
		Task<PaginatedListDto<CustomerDto>> GetAllCustomersByReferancePaginationAsync(PaginationRequest paginationRequest, string referanceName = null,string status= "all" , string search = "all");
		Task<bool> DeleteCustomerAsync(string id);

	}
}
