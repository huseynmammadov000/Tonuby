using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.CompanyServices
{
	public interface ICompanyService
	{
		Task<CompanyDto> AddCompanyAsync(CompanyDto companyDto);

		Task<List<CompanyDto>> GetAllCompaniesAsync();

		Task<CompanyDto> GetCompanyByIdAsync(string companyId);

		Task<CompanyDto> UpdateCompanyAsync(string companyId, CompanyDto companyDto);

		Task DeleteCompanyAsync(string companyId);

		Task<List<CustomerDto>> GetCompanyCustomersAsync(string companyId);

		Task<List<CategoryCompanyDto>> GetCompanyCategoriesAsync(string companyId);

		Task<PaginatedListDto<CompanyDto>> GetAllCompaniesPaginationAsync(PaginationRequest paginationRequest);
		Task<List<CategoryCompanyDto>> GetCompanyCategoryMonthlyReport(string companyId, int year, int month);
	}
}
