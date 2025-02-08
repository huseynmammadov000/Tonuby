using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.PersonalCompanyCategoryServices;

public class PersonalCompanyCategoryService : IPersonalCompanyCategoryService
{
	private readonly IMapper _mapper;
	private readonly AppDbContext _context;

	public PersonalCompanyCategoryService(IMapper mapper, AppDbContext context)
	{
		_mapper = mapper;
		_context = context;
	}

	public async Task<List<PersonalCompanyCategoryDto>> GetDailySalesByCategoriesAsync(string companyId, DateTime startDate, DateTime endDate)
	{
		var categories = await _context.PersonalCompanyCategories
			.Include(pcc => pcc.DailySales)
			.Where(pcc => pcc.CompanyId == companyId)
			.ToListAsync();

		foreach (var category in categories)
		{
			category.DailySales = category.DailySales
				.Where(ds => ds.Date >= startDate && ds.Date <= endDate)
				.ToList();
		}

		var categoryDtos = _mapper.Map<List<PersonalCompanyCategoryDto>>(categories);

		return categoryDtos;
	}


	public async Task<PersonalCompanyCategoryDto> CreatePersonalCompanyCategoryAsync(PersonalCompanyCategoryDto personalCompanyCategoryDto)
	{

		var isCategoryExists = await _context.PersonalCompanyCategories
			.AnyAsync(pcc =>
				pcc.PersonalCompanyCategoryName == personalCompanyCategoryDto.PersonalCompanyCategoryName);

		if (isCategoryExists)
		{
			throw new InvalidOperationException($"Category Name '{personalCompanyCategoryDto.PersonalCompanyCategoryName}' already exists.");
		}

		var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyName == personalCompanyCategoryDto.CompanyName);
		if (company == null)
		{
			throw new InvalidOperationException($" '{personalCompanyCategoryDto.CompanyName}' not found.");
		}

		var personalCompanyCategory = _mapper.Map<PersonalCompanyCategory>(personalCompanyCategoryDto);
		personalCompanyCategory.Id = Guid.NewGuid().ToString();
		personalCompanyCategory.CompanyId = company.Id;
		personalCompanyCategory.CreatedTime = DateTime.Now;

		await _context.PersonalCompanyCategories.AddAsync(personalCompanyCategory);
		await _context.SaveChangesAsync();

		return _mapper.Map<PersonalCompanyCategoryDto>(personalCompanyCategory);
	}




	public async Task<bool> DeletePersonalCompanyCategoryAsync(string id)
	{
		using var transaction = await _context.Database.BeginTransactionAsync();
		try
		{
			var products = await _context.Products
				.Where(p => p.PersonalCompanyCategoryId == id)
				.ToListAsync();

			foreach (var product in products)
			{
				var checkouts = await _context.Checkouts
					.Where(c => c.ProductId == product.Id)
					.ToListAsync();

				foreach (var checkout in checkouts)
				{
					var customer = await _context.Customers
					.FirstOrDefaultAsync(c => c.Id == checkout.CustomerId);

					if (customer != null)
					{
						customer.Profit -= (double)checkout.Gain;
						customer.Expense -= (double)checkout.Expense;
						_context.Customers.Update(customer);
					}

					if (!string.IsNullOrEmpty(checkout.CompanyId))
					{
						var company = _context.Companies.Local.FirstOrDefault(c => c.Id == checkout.CompanyId);

						if (company == null)
						{
							company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == checkout.CompanyId);
						}

						if (company != null)
						{
							company.TotalIncome -= (double)checkout.Gain;
							company.TotalExpense -= (double)checkout.Expense;
							company.TotalBalance -= ((double)checkout.Gain - (double)checkout.Expense);

							_context.Companies.Update(company);
						}
					}
				}

				_context.Checkouts.RemoveRange(checkouts);

				_context.Products.Remove(product);
			}

			var category = await _context.PersonalCompanyCategories.FindAsync(id);
			if (category != null)
			{
				var company = _context.Companies.Local.FirstOrDefault(c => c.Id == category.CompanyId);

				if (company == null)
				{
					company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == category.CompanyId);
				}

				if (company != null)
				{
					company.TotalIncome -= (double)category.PersonalCompanyCategoryGain;
					company.TotalExpense -= (double)category.PersonalCompanyCategoryExpense;
					company.TotalBalance -= ((double)category.PersonalCompanyCategoryGain - (double)category.PersonalCompanyCategoryExpense);

					_context.Companies.Update(company);
				}

				_context.PersonalCompanyCategories.Remove(category);
			}

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return true;
		}
		catch
		{
			await transaction.RollbackAsync();
			throw;
		}
	}




	public async Task<IEnumerable<CategorySummary>> GetCategorySummaryAsync(string companyId, DateTime startDate, DateTime endDate)
	{
		var categories = await _context.PersonalCompanyCategories
			.Where(c => c.CompanyId == companyId)
			.ToListAsync();

		var categorySummary = new List<CategorySummary>();

		foreach (var category in categories)
		{
			var dailySales = await _context.DailySales
				.Where(ds => ds.PersonalCompanyCategoryId == category.Id &&
							 ds.Date >= startDate &&
							 ds.Date <= endDate)
				.ToListAsync();

			var totalSales = dailySales.Sum(ds => ds.SalesCount);
			var totalGain = dailySales.Sum(ds => ds.TotalGain);
			var totalExpense = dailySales.Sum(ds => ds.TotalExpense);
			var netProfit = totalGain - totalExpense;

			categorySummary.Add(new CategorySummary
			{
				CategoryId = category.Id,
				CategoryName = category.PersonalCompanyCategoryName,
				TotalSales = totalSales,
				TotalGain = totalGain,
				TotalExpense = totalExpense,
				NetProfit = netProfit
			});
		}

		return categorySummary;
	}



	public async Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoriesByCompanyIdAsync(string companyId)
	{
		var categories = await _context.PersonalCompanyCategories
			.Where(c => c.CompanyId == companyId)
			.ToListAsync();

		return _mapper.Map<List<PersonalCompanyCategoryDto>>(categories);
	}

	public async Task<List<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesAsync()
	{
		var personalCompanyCategories = await _context.PersonalCompanyCategories
	   .Select(pcc => new PersonalCompanyCategoryDto
	   {
		   Id = pcc.Id,
		   PersonalCompanyCategoryName = pcc.PersonalCompanyCategoryName,
		   PersonalCompanyCategoryGain = pcc.PersonalCompanyCategoryGain,
		   PersonalCompanyCategoryExpense = pcc.PersonalCompanyCategoryExpense,
		   CompanyId = pcc.CompanyId,
		   CompanyName = pcc.Company != null ? pcc.Company.CompanyName : null,

	   })
		.ToListAsync();

		return personalCompanyCategories;
	}

	public async Task<PaginatedListDto<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesPaginationAsync(PaginationRequest paginationRequest)
	{
		var query = _context.PersonalCompanyCategories
			.Include(c => c.Company)
		.Include(c => c.Products)
		.OrderByDescending(c=> c.CreatedTime)
		.AsQueryable();

		var totalItems = await query.CountAsync();

		var categories = await query
			.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync();

		var categoryDtos = categories.Select(category => new PersonalCompanyCategoryDto
		{
			Id = category.Id,
			PersonalCompanyCategoryName = category.PersonalCompanyCategoryName,
			PersonalCompanyCategoryGain = category.PersonalCompanyCategoryGain,
			PersonalCompanyCategoryExpense = category.PersonalCompanyCategoryExpense,
			CompanyId = category.CompanyId,
			CompanyName = category.Company?.CompanyName,
		}).ToList();

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<PersonalCompanyCategoryDto>(categoryDtos, paginationMeta);
	}



	public async Task<UpdatePersonalCompanyCategoryDto> UpdatePersonalCompanyCategoryAsync(
string id, UpdatePersonalCompanyCategoryDto personalCompanyCategoryDto)
	{
		var category = await _context.PersonalCompanyCategories
			.Include(c => c.Company)
			.FirstOrDefaultAsync(c => c.Id == id);

		if (category == null)
			throw new KeyNotFoundException("Kategori tapılmadı.");

		if (!string.IsNullOrWhiteSpace(personalCompanyCategoryDto.CompanyName))
		{
			var company = await _context.Companies
				.FirstOrDefaultAsync(c => c.CompanyName == personalCompanyCategoryDto.CompanyName);

			if (company == null)
			{
				company = new Company
				{
					Id = Guid.NewGuid().ToString(),
					CompanyName = personalCompanyCategoryDto.CompanyName,
					PersonalCompanyCategories = new List<PersonalCompanyCategory>()
				};

				_context.Companies.Add(company);
				await _context.SaveChangesAsync();
			}

			category.CompanyId = company.Id;
			category.Company = company;
		}

		category.PersonalCompanyCategoryName = personalCompanyCategoryDto.PersonalCompanyCategoryName
			?? category.PersonalCompanyCategoryName;

		_context.PersonalCompanyCategories.Update(category);
		await _context.SaveChangesAsync();

		return new UpdatePersonalCompanyCategoryDto
		{
			PersonalCompanyCategoryName = category.PersonalCompanyCategoryName,
			CompanyName = category.Company?.CompanyName
		};
	}
}
