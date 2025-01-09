using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.CompanyServices
{
	public class CompanyService:ICompanyService
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;

		public CompanyService(AppDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<CompanyDto> AddCompanyAsync(CompanyDto companyDto)
		{
			var company = new Company
			{
				Id = Guid.NewGuid().ToString(),
				CompanyName = companyDto.CompanyName
			};

			if (companyDto.CategoryCompanyNames != null && companyDto.CategoryCompanyNames.Any())
			{
				company.CategoryCompanies = companyDto.CategoryCompanyNames.Select(name => new CategoryCompany
				{
					Id = Guid.NewGuid().ToString(),
					CategoryCompanyName = name,
					CompanyId = company.Id,
					CategoryGain = 0,
					CategoryExpense = 0,
					Company = company
				}).ToList();
			}

			await _context.Companies.AddAsync(company);
			await _context.SaveChangesAsync();

			return _mapper.Map<CompanyDto>(company);
		}

		public async Task<List<CompanyDto>> GetAllCompaniesAsync()
		{
			var companies = await _context.Companies
				.Include(c => c.Customers)
				.Include(c => c.CategoryCompanies)
				.ToListAsync();

			return _mapper.Map<List<CompanyDto>>(companies);
		}

		public async Task<CompanyDto> GetCompanyByIdAsync(string companyId)
		{
			var company = await _context.Companies
		.Include(c => c.CategoryCompanies) 
		.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi.");

			var companyDto = new CompanyDto
			{
				Id = company.Id,
				CompanyName = company.CompanyName,
				CategoryCompanyNames = company.CategoryCompanies
					?.Select(cc => cc.CategoryCompanyName) 
					.ToList()
			};

			return companyDto;
		}

		public async Task<CompanyDto> UpdateCompanyAsync(string companyId, CompanyDto companyDto)
		{
			var company = await _context.Companies
				.Include(c => c.CategoryCompanies) 
				.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi.");

			company.CompanyName = companyDto.CompanyName;

			if (companyDto.CategoryCompanyNames != null && companyDto.CategoryCompanyNames.Any())
			{
				var existingCategories = company.CategoryCompanies ?? new List<CategoryCompany>();

				var categoriesToRemove = existingCategories
					.Where(cc => !companyDto.CategoryCompanyNames.Contains(cc.CategoryCompanyName))
					.ToList();

				foreach (var category in categoriesToRemove)
				{
					company.CategoryCompanies.Remove(category);
					_context.CategoryCompanies.Remove(category);
				}

				var categoriesToAdd = companyDto.CategoryCompanyNames
					.Except(existingCategories.Select(cc => cc.CategoryCompanyName))
					.ToList();

				foreach (var categoryName in categoriesToAdd)
				{
					var newCategoryCompany = new CategoryCompany
					{
						Id = Guid.NewGuid().ToString(),
						CategoryCompanyName = categoryName,
						CompanyId = company.Id,
						CategoryExpense = 0,
						CategoryGain = 0,
					};
					if (company.CategoryCompanies == null)
					{
						company.CategoryCompanies = new List<CategoryCompany>();
					}
					newCategoryCompany.Id = Guid.NewGuid().ToString();

					company.CategoryCompanies.Add(newCategoryCompany);
					_context.CategoryCompanies.Add(newCategoryCompany);
					
					await _context.SaveChangesAsync();

				}

			}

			await _context.SaveChangesAsync();

			return _mapper.Map<CompanyDto>(company);
		}


		public async Task DeleteCompanyAsync(string companyId)
		{
			var relatedCustomers = _context.Customers.Where(c => c.CompanyId == companyId);
			_context.Customers.RemoveRange(relatedCustomers);

			var company = await _context.Companies.FindAsync(companyId);
			

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi	.");

			_context.Companies.Remove(company);
			await _context.SaveChangesAsync();
		}

		public async Task<List<CustomerDto>> GetCompanyCustomersAsync(string companyId)
		{
			var company = await _context.Companies
				.Include(c => c.Customers)
				.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi.");

			return _mapper.Map<List<CustomerDto>>(company.Customers);
		}

		public async Task<List<CategoryCompanyDto>> GetCompanyCategoriesAsync(string companyId)
		{
			var company = await _context.Companies
				.Include(c => c.CategoryCompanies)
				.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi.");

			return _mapper.Map<List<CategoryCompanyDto>>(company.CategoryCompanies);
		}

		public async Task<PaginatedListDto<CompanyDto>> GetAllCompaniesPaginationAsync(PaginationRequest paginationRequest)
		{
			var query = _context.Companies
				.Include(c => c.CategoryCompanies) 
				.AsQueryable();

			var totalItems = await query.CountAsync();

			var companies = await query
				.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
				.Take(paginationRequest.PageSize)
				.ToListAsync();

			var companyDtos = companies.Select(company => new CompanyDto
			{
				Id = company.Id,
				CompanyName = company.CompanyName,
				CategoryCompanyNames = company.CategoryCompanies?.Select(cc => cc.CategoryCompanyName).ToList() 
			}).ToList();

			var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

			return new PaginatedListDto<CompanyDto>(companyDtos, paginationMeta);
		}

		public async Task<List<CategoryCompanyDto>> GetCompanyCategoryMonthlyReport(string companyId, int year, int month)
		{
			var categoryCompanies = await _context.CategoryCompanies
				.Where(cc => cc.CompanyId == companyId)
				.Include(cc => cc.DailySales)
				.ToListAsync();

			
			

			if (categoryCompanies == null || categoryCompanies.Count == 0)
			{
				throw new KeyNotFoundException("Bu şirkete aid kategoriyalar tapilmadi.");
			}

			return categoryCompanies.Select(categoryCompany =>
			{
				var allDailySales = categoryCompany.DailySales.ToList();

				var monthlyDailySales = allDailySales
					.Where(ds => ds.Year == year && ds.Month == month)
					.ToList();


				var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
				{
					var daySales = monthlyDailySales.FirstOrDefault(ds => ds.Day == day);
					return new DailySalesDto
					{
						Day = day,
						SalesCount = daySales?.SalesCount ?? 0 
					};
				}).ToList();

				return new CategoryCompanyDto
				{
					Id = categoryCompany.Id,
					CategoryCompanyName = categoryCompany.CategoryCompanyName,
					DailySales = dailySales,
					CategoryCompanyGain = categoryCompany.CategoryGain ?? 0,
					CategoryCompanyExpense = categoryCompany.CategoryExpense ?? 0
				};
			}).ToList();
		}


	}
}

