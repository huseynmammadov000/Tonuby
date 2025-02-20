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

		//var isCategoryExists = await _context.PersonalCompanyCategories
		//	.AnyAsync(pcc =>
		//		pcc.PersonalCompanyCategoryName == personalCompanyCategoryDto.PersonalCompanyCategoryName);

		//if (isCategoryExists)
		//{
		//	throw new InvalidOperationException($"Category Name '{personalCompanyCategoryDto.PersonalCompanyCategoryName}' already exists.");
		//}

		var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyName == personalCompanyCategoryDto.CompanyName && c.Id == personalCompanyCategoryDto.CompanyId);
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




	//public async Task<bool> DeletePersonalCompanyCategoryAsync(string id)
	//{
	//	using var transaction = await _context.Database.BeginTransactionAsync();
	//	try
	//	{
	//		var products = await _context.Products
	//			.Where(p => p.PersonalCompanyCategoryId == id)
	//			.ToListAsync();


	//		foreach (var product in products)
	//		{
	//			var checkouts = await _context.Checkouts
	//				.Where(c => c.PersonalCompanyCategoryId == product.Id)
	//				.ToListAsync();


	//			foreach (var checkout in checkouts)
	//			{
	//				var customer = await _context.Customers
	//				.FirstOrDefaultAsync(c => c.Id == checkout.CustomerId);

	//				if (customer != null)
	//				{
	//					customer.Profit -= (double)checkout.Gain;
	//					customer.Expense -= (double)checkout.Expense;
	//					_context.Customers.Update(customer);
	//				}

	//				if (!string.IsNullOrEmpty(checkout.CompanyId))
	//				{
	//					var company = _context.Companies.Local.FirstOrDefault(c => c.Id == checkout.CompanyId);

	//					if (company == null)
	//					{
	//						company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == checkout.CompanyId);
	//					}

	//					if (company != null)
	//					{
	//						company.TotalIncome -= (double)checkout.Gain;
	//						company.TotalExpense -= (double)checkout.Expense;
	//						company.TotalBalance -= ((double)checkout.Gain - (double)checkout.Expense);

	//						_context.Companies.Update(company);
	//					}
	//					var dailySale = _context.DailySales.AsNoTracking().FirstOrDefault(ds => (ds.Date == checkout.DateTime && ds.PersonalCompanyCategoryId == checkout.PersonalCompanyCategoryId));
	//					dailySale.SalesCount -= 1;
	//					dailySale.TotalGain -= (double)checkout.Gain;
	//					dailySale.TotalExpense -= (double)checkout.Expense;

	//					_context.Update(dailySale);
	//				}
	//			}

	//			_context.Checkouts.RemoveRange(checkouts);


	//		}

	//		var category = await _context.PersonalCompanyCategories.FindAsync(id);
	//		if (category != null)
	//		{
	//			var company = _context.Companies.Local.FirstOrDefault(c => c.Id == category.CompanyId);

	//			if (company == null)
	//			{
	//				company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == category.CompanyId);
	//			}

	//			if (company != null)
	//			{
	//				company.TotalIncome -= (double)category.PersonalCompanyCategoryGain;
	//				company.TotalExpense -= (double)category.PersonalCompanyCategoryExpense;
	//				company.TotalBalance -= ((double)category.PersonalCompanyCategoryGain - (double)category.PersonalCompanyCategoryExpense);

	//				_context.Companies.Update(company);
	//			}

	//			_context.PersonalCompanyCategories.Remove(category);
	//		}

	//		await _context.SaveChangesAsync();
	//		await transaction.CommitAsync();

	//		return true;
	//	}
	//	catch
	//	{
	//		await transaction.RollbackAsync();
	//		throw;
	//	}
	//}

	public async Task<bool> DeletePersonalCompanyCategoryAsync(string id)
	{
		using var transaction = await _context.Database.BeginTransactionAsync();

		try
		{
			var pcc = await _context.PersonalCompanyCategories
				.Include(pcc => pcc.Checkouts)
				.FirstOrDefaultAsync(pcc => pcc.Id == id);

		
				

			if (pcc == null)
			{
				throw new Exception("PCC not found!");
			}
			var checkouts = pcc.Checkouts.ToList();

			if (checkouts.Any())
			{
				
				double totalGain = (double)checkouts.Sum(c => c.Gain);
				double totalExpense = (double)checkouts.Sum(c => c.Expense);

				


				var company = await _context.Companies
					.FirstOrDefaultAsync(c => c.Id == pcc.CompanyId);

				if (company != null)
				{
					
					company.TotalIncome -= totalGain;
					company.TotalExpense -= totalExpense;
					company.TotalBalance = company.TotalIncome - company.TotalExpense;
					_context.Companies.Update(company);
				}

				
				var groupedCheckouts = checkouts.GroupBy(c => new { c.DateTime, c.PersonalCompanyCategoryId });

				foreach (var group in groupedCheckouts)
				{
					var checkoutList = group.ToList();
					var date = group.Key.DateTime;
					var categoryId = group.Key.PersonalCompanyCategoryId;

					var dailySale = await _context.DailySales
						.AsNoTracking() 
						.FirstOrDefaultAsync(ds =>
							ds.Date == date &&
							ds.PersonalCompanyCategoryId == categoryId);

					if (dailySale != null)
					{
						
						dailySale.TotalGain -= (double)checkoutList.Sum(c => c.Gain);
						dailySale.TotalExpense -= (double)checkoutList.Sum(c => c.Expense);
						dailySale.SalesCount -= checkoutList.Count;

						
						if (dailySale.SalesCount <= 0)
						{
							_context.DailySales.Remove(dailySale);
						}
						else
						{
							_context.DailySales.Update(dailySale);
						}
					}
				}
				var customerIds = checkouts.Select(c => c.CustomerId).Distinct().ToList();
				var customers = await _context.Customers.Where(c => customerIds.Contains(c.Id)).ToListAsync();

				foreach (var customer in customers)
				{
					var customerCheckouts = checkouts.Where(c => c.CustomerId == customer.Id);
					customer.Profit -= (double)customerCheckouts.Sum(c => c.Gain);
					customer.Expense -= (double)customerCheckouts.Sum(c => c.Expense);

					_context.Customers.Update(customer);
				}


				
				_context.Checkouts.RemoveRange(checkouts);


				var products = await _context.Products
					.AsNoTracking()
					.Where(p=> p.PersonalCompanyCategoryId == pcc.Id)
					.ToListAsync();

				_context.Products.RemoveRange(products);



			}


			_context.PersonalCompanyCategories.Remove(pcc);

			
			await _context.SaveChangesAsync();

			
			await transaction.CommitAsync();
			return true;
		}
		catch (Exception ex)
		{

			await transaction.RollbackAsync();
			throw new Exception("Error deleting pcc: " + ex.Message);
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
		.OrderByDescending(c => c.CreatedTime)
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
			throw new KeyNotFoundException("Kategoriya tapılmadı.");

		//if (!string.IsNullOrWhiteSpace(personalCompanyCategoryDto.CompanyName))
		//{
		//	var company = await _context.Companies
		//		.FirstOrDefaultAsync(c => c.CompanyName == personalCompanyCategoryDto.CompanyName && c.Id == personalCompanyCategoryDto.CompanyId);

		//	if (company == null)
		//	{
		//		company = new Company
		//		{
		//			Id = Guid.NewGuid().ToString(),
		//			CompanyName = personalCompanyCategoryDto.CompanyName,
		//			PersonalCompanyCategories = new List<PersonalCompanyCategory>()
		//		};

		//		_context.Companies.Add(company);
		//		await _context.SaveChangesAsync();
		//	}

		//	category.CompanyId = company.Id;
		//	category.Company = company;
		//}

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
