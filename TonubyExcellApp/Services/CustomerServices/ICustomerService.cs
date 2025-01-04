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
		Task<CustomerDto> UpdateCustomerAsync(string id, CustomerDto customerDto);
		Task<bool> DeleteCustomerAsync(string id);
	}
}
