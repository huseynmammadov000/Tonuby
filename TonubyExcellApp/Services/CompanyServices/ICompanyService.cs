using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.MoneyTransferData;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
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
		Task<bool> MoneyTransferAsync(MoneyTransferDto moneyTransferDto);
		Task<PaginatedListDto<MoneyTransferDataDto>> GetMoneyTransferDatas(string companyId, PaginationRequest paginationRequest);

		//Task<List<CategoryCompanyDto>> GetCompanyCategoriesAsync(string companyId);
		Task<PaginatedListDto<MoneyTransferDataDto>> GetMoneyTransferDataByDateRangeAsync(string companyId, DateTime startDate, DateTime endDate, PaginationRequest paginationRequest);
		Task<PaginatedListDto<CompanyDto>> GetAllCompaniesPaginationAsync(PaginationRequest paginationRequest);
		Task<List<CategoryCompanyDto>> GetCompanyCategoryMonthlyReport(string companyId, int year, int month);
		Task<List<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesByCompany(string companyId);
	}
}
