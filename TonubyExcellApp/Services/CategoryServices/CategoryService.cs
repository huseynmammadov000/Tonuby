using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.CategoryServices
{
	public class CategoryService : ICategoryService
	{
		private readonly IMapper _mapper;
		private readonly AppDbContext _context;

		public CategoryService(IMapper mapper, AppDbContext context)
		{
			_mapper = mapper;
			_context = context;
		}

		public async Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto)
		{
			var existedCategory = await _context.Categories
				.AsNoTracking()
				.FirstOrDefaultAsync(c => c.CategoryName == categoryDto.CategoryName);

			if (existedCategory != null)
			{
				throw new InvalidOperationException($"Category with name '{categoryDto.CategoryName}' already exists.");
			}

			var category = _mapper.Map<Category>(categoryDto);

			category.Id = Guid.NewGuid().ToString();

			category.Products = null;

			await _context.Categories.AddAsync(category);
			await _context.SaveChangesAsync();

			return _mapper.Map<CategoryDto>(category);
		}


		public async Task<List<CategoryDto>> GetAllCategoriesAsync()
		{
			var categories = await _context.Categories.Include(c => c.Products).ToListAsync();
			return _mapper.Map<List<CategoryDto>>(categories);
		}

		public async Task<CategoryDto> GetCategoryByIdAsync(string id)
		{
			var category = await _context.Categories
				.Include(c => c.Products)
				.FirstOrDefaultAsync(c => c.Id == id);

			if (category == null) return null;

			return _mapper.Map<CategoryDto>(category);
		}

		public async Task<CategoryDto> UpdateCategoryAsync(string id, CategoryDto categoryDto)
		{
			var category = await _context.Categories
	  .Include(c => c.Products)
	  .FirstOrDefaultAsync(c => c.Id == id);

			if (category == null)
				throw new ArgumentException($"Category with ID {id} not found.");

			_mapper.Map(categoryDto, category);

			//if (categoryDto.Products != null && categoryDto.Products.Count > 0)
			//{

			//	foreach (var product in categoryDto.Products)
			//	{
			//		var newProduct = _mapper.Map<Product>(product);
			//		category.Products.Add(newProduct);
			//	}
			//	// ProductDto listesini Product nesnelerine dönüştür
			//	//var newProducts = _mapper.Map<List<Product>>(categoryDto.Products);

			//	//// Mevcut Product listesini güncelle
			//	//category.Products = newProducts;
			//}
			category.Id = id;
			category.Products = null;


			_context.Categories.Update(category);
			await _context.SaveChangesAsync();

			return _mapper.Map<CategoryDto>(category);
		}

		public async Task<bool> DeleteCategoryAsync(string id)
		{
			var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
			if (category == null) return false;

			_context.Categories.Remove(category);
			await _context.SaveChangesAsync();

			return true;
		}

		public async Task<List<ProductDto>> GetProductsByCategoryIdAsync(string categoryId)
		{
			var category = await _context.Categories
				.Include(c => c.Products)
				.FirstOrDefaultAsync(c => c.Id == categoryId);

			if (category == null) return null;

			return _mapper.Map<List<ProductDto>>(category.Products);
		}

		public async Task<List<CategoryDto>> GetCategoryMonthlyReport(int year, int month)
		{
			var startDate = new DateTime(year, month, 1);
			var endDate = startDate.AddMonths(1).AddDays(-1);

			var categories = await _context.Categories
				.Include(c => c.Products)
				.ToListAsync();

			var checkouts = await _context.Checkouts
				.Include(c => c.Product)
				.Where(c => c.DateTime >= startDate && c.DateTime <= endDate)
				.ToListAsync();

			return categories.Select(category =>
			{
				var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
				{
					var dayStart = new DateTime(year, month, day);
					var dayEnd = dayStart.AddDays(1);

					var dailyCheckouts = checkouts.Where(c =>
						c.Product.CategoryId == category.Id &&
						c.DateTime >= dayStart && c.DateTime < dayEnd);

					return new DailySalesDto
					{
						Day = day,
						SalesCount = dailyCheckouts.Count() 
					};
				}).ToList();

				var monthlyCheckouts = checkouts.Where(c => c.Product.CategoryId == category.Id);

				double totalGain = monthlyCheckouts.Sum(c => c.Gain ?? 0);
				double totalExpense = monthlyCheckouts.Sum(c => c.Expense ?? 0);

				return new CategoryDto
				{
					Id = category.Id,
					CategoryName = category.CategoryName,
					DailySales = dailySales,
					CategoryGain = totalGain, 
					CategoryExpense = totalExpense, 
					
				};
			}).ToList();
		}

	}


}

