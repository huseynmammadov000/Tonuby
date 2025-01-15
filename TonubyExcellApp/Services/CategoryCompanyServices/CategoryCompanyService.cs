using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.CategoryCompanyServices
{
	public class CategoryCompanyService:ICategoryCompanyService
	{
		private readonly IMapper _mapper;
		private readonly AppDbContext _context;

		public CategoryCompanyService(IMapper mapper, AppDbContext context)
		{
			_mapper = mapper;
			_context = context;
		}

		public async Task<CategoryCompanyDto> CreateCategoryCompanyAsync(CategoryCompanyDto categoryCompanyDto)
		{
			var existingCategoryCompany = await _context.CategoryCompanies
				.AsNoTracking()
				.FirstOrDefaultAsync(cc => cc.CategoryCompanyName == categoryCompanyDto.CategoryCompanyName);

			if (existingCategoryCompany != null)
			{
				throw new InvalidOperationException($"CategoryCompany with name '{categoryCompanyDto.CategoryCompanyName}' already exists.");
			}

			var categoryCompany = _mapper.Map<CategoryCompany>(categoryCompanyDto);
			categoryCompany.Id = Guid.NewGuid().ToString();

			await _context.CategoryCompanies.AddAsync(categoryCompany);
			await _context.SaveChangesAsync();

			return _mapper.Map<CategoryCompanyDto>(categoryCompany);
		}

		public async Task<List<CategoryCompanyDto>> GetAllCategoryCompaniesAsync()
		{
			var categoryCompanies = await _context.CategoryCompanies
				.Include(cc => cc.Company)
				.ToListAsync();

			return _mapper.Map<List<CategoryCompanyDto>>(categoryCompanies);
		}

		public async Task<CategoryCompanyDto> GetCategoryCompanyByIdAsync(string id)
		{
			var categoryCompany = await _context.CategoryCompanies
				.Include(cc => cc.Company)
				.FirstOrDefaultAsync(cc => cc.Id == id);

			if (categoryCompany == null) return null;

			return _mapper.Map<CategoryCompanyDto>(categoryCompany);
		}

		public async Task<CategoryCompanyDto> UpdateCategoryCompanyAsync(string id, CategoryCompanyDto categoryCompanyDto)
		{
			var categoryCompany = await _context.CategoryCompanies.FirstOrDefaultAsync(cc => cc.Id == id);

			if (categoryCompany == null)
				throw new ArgumentException($"CategoryCompany with ID {id} not found.");

			_mapper.Map(categoryCompanyDto, categoryCompany);
			categoryCompany.Id = id;

			_context.CategoryCompanies.Update(categoryCompany);
			await _context.SaveChangesAsync();

			return _mapper.Map<CategoryCompanyDto>(categoryCompany);
		}

		public async Task<bool> DeleteCategoryCompanyAsync(string id)
		{
			var categoryCompany = await _context.CategoryCompanies.FirstOrDefaultAsync(cc => cc.Id == id);
			if (categoryCompany == null) return false;

			_context.CategoryCompanies.Remove(categoryCompany);
			await _context.SaveChangesAsync();

			return true;
		}

		//public async Task<List<ProductDto>> GetProductsByCategoryCompanyIdAsync(string categoryCompanyId)
		//{
		//	var categoryCompany = await _context.CategoryCompanies
		//		.Include(cc => cc.Company)
		//		.FirstOrDefaultAsync(cc => cc.Id == categoryCompanyId);

		//	if (categoryCompany == null) return null;

		//	var products = await _context.Products
		//		.Where(p => p.CategoryId == categoryCompanyId)
		//		.ToListAsync();

		//	return _mapper.Map<List<ProductDto>>(products);
		//}

		//public async Task<List<CategoryCompanyDto>> GetCategoryCompanyMonthlyReport(int year, int month)
		//{
		//	var categoryCompanies = await _context.CategoryCompanies
		//		.Include(cc => cc.DailySales) 
		//		.Include(cc => cc.Company) 
		//		.ToListAsync();

		//	return categoryCompanies.Select(categoryCompany =>
		//	{
		//		var monthlyDailySales = categoryCompany.DailySales
		//			.Where(ds => ds.Year == year && ds.Month == month)
		//			.ToList();

		//		var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
		//		{
		//			var daySales = monthlyDailySales.FirstOrDefault(ds => ds.Day == day);
		//			return new DailySalesDto
		//			{
		//				Day = day,
		//				SalesCount = daySales?.SalesCount ?? 0 
		//			};
		//		}).ToList();

		//		return new CategoryCompanyDto
		//		{
		//			Id = categoryCompany.Id,
		//			CategoryCompanyName = categoryCompany.CategoryCompanyName,
		//			DailySales = dailySales,
		//			CategoryCompanyGain = categoryCompany.CategoryGain ?? 0,
		//			CategoryCompanyExpense = categoryCompany.CategoryExpense ?? 0
		//		};
		//	}).ToList();
		//}

		//public async Task<List<CategoryCompanyDto>> GetCategoryMonthlyIncomeAndExpense(int year, int month)
		//{
		//	var monthlyCheckouts = await _context.Checkouts
		//		.Where(co => co.DateTime.HasValue &&
		//					 co.DateTime.Value.Year == year &&
		//					 co.DateTime.Value.Month == month)
		//		.ToListAsync();

		//	var categoryCompanies = await _context.CategoryCompanies
		//		.Include(cc => cc.DailySales) 
		//		.ToListAsync();

		//	var categoryCompanyDtos = categoryCompanies.Select(categoryCompany =>
		//	{
		//		var relatedCheckouts = monthlyCheckouts
		//			.Where(co => co.CategoryName == categoryCompany.CategoryCompanyName) 
		//			.ToList();

		//		var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
		//		{
		//			var daySales = relatedCheckouts
		//				.Where(co => co.DateTime.HasValue && co.DateTime.Value.Day == day);

		//			return new DailySalesDto
		//			{
		//				Day = day,
		//				SalesCount = daySales.Count()
		//			};
		//		}).ToList();

		//		var totalGain = relatedCheckouts.Sum(co => co.Gain ?? 0); 
		//		var totalExpense = relatedCheckouts.Sum(co => co.Expense ?? 0); 

		//		return new CategoryCompanyDto
		//		{
		//			Id = categoryCompany.Id,
		//			CategoryCompanyName = categoryCompany.CategoryCompanyName,
		//			DailySales = dailySales,
		//			CategoryCompanyGain = totalGain,
		//			CategoryCompanyExpense = totalExpense
		//		};
		//	}).ToList();

		//	return categoryCompanyDtos;
		//}



	}
}
