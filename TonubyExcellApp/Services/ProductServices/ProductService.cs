using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.ProductServices
{
	public class ProductService : IProductService
	{
		private readonly IMapper _mapper;
		private readonly AppDbContext _context;

		public ProductService(IMapper mapper, AppDbContext context)
		{
			_mapper = mapper;
			_context = context;
		}

		public async Task<List<ProductSalesDto>> GetProductSalesReportAsync(int year, int month, int topN)
		{
			var startDate = new DateTime(year, month, 1);
			var endDate = startDate.AddMonths(1).AddDays(-1);

			var salesReport = await _context.Checkouts
				.Where(c => c.DateTime >= startDate && c.DateTime <= endDate)
				.GroupBy(c => c.Product.Name)
				.Select(group => new ProductSalesDto
				{
					ProductName = group.Key,
					SalesCount = group.Count()
				})
				.OrderByDescending(p => p.SalesCount)
				.Take(topN)
				.ToListAsync();

			return salesReport;
		}

		public async Task<List<ProductSalesDto>> GetProductsByDateAsync(string companyId, DateTime startDate, DateTime endDate)
		{
			var salesReport = await _context.Checkouts
				.Where(c => c.DateTime >= startDate && c.DateTime <= endDate)
				.Where(c => c.Product.PersonalCompanyCategory.CompanyId == companyId)
				.Where(c => c.Product.IsTransaction == false)
				.GroupBy(c => new { c.Product.Name, c.Product.PersonalCompanyCategoryId })

				.Select(group => new ProductSalesDto
				{
					ProductName = group.Key.Name,
					ProductCategoryId = group.Key.PersonalCompanyCategoryId,
					SalesCount = group.Count(),
					TotalGain = (double)group.Sum(p => p.Gain),
					TotalExpense = (double)group.Sum(p => p.Expense),
				})
				.OrderByDescending(p => p.SalesCount)
				.ToListAsync();

			return salesReport;
		}


		public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
		{
			if (string.IsNullOrWhiteSpace(productDto.PersonalCompanyCategoryName))
			{
				throw new ArgumentException("Kategoriya adı boş ola bilmez.");
			}

			var category = await _context.PersonalCompanyCategories.FirstOrDefaultAsync(c =>
				c.PersonalCompanyCategoryName == productDto.PersonalCompanyCategoryName && c.Id == productDto.PersonalCompanyCategoryId);

			if (category == null)
			{

				throw new Exception("");
			}

			var product = _mapper.Map<Product>(productDto);
			product.Id = Guid.NewGuid().ToString();

			product.PersonalCompanyCategoryId = category.Id;
			product.CreatedTime = DateTime.Now;

			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();

			var result = _mapper.Map<ProductDto>(product);
			result.PersonalCompanyCategoryName = category.PersonalCompanyCategoryName;
			result.PersonalCompanyCategoryId = category.Id;

			return result;
		}






		public async Task<PaginatedListDto<ProductDto>> GetAllProductsPaginationAsync(PaginationRequest paginationRequest)
		{
			var query = _context.Products
				.OrderByDescending(p => p.CreatedTime)
				.Include(p => p.PersonalCompanyCategory)
				.AsQueryable();

			var totalItems = await query.CountAsync();
			var products = await query
		.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
		.Take(paginationRequest.PageSize)
		.ToListAsync();


			var productDtos = _mapper.Map<List<ProductDto>>(products);


			var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

			return new PaginatedListDto<ProductDto>(productDtos, paginationMeta);
		}

		public async Task<List<ProductDto>> GetAllProductsAsync()
		{
			var products = await _context.Products
				.ToListAsync();

			return _mapper.Map<List<ProductDto>>(products);
		}

		public async Task<ProductDto> GetProductByIdAsync(string id)
		{
			var product = await _context.Products
				.Include(p => p.PersonalCompanyCategory)
				.FirstOrDefaultAsync(p => p.Id == id);

			if (product == null) return null;

			return _mapper.Map<ProductDto>(product);
		}

		public async Task<ProductDto> UpdateProductAsync(string id, ProductDto productDto)
		{
			var product = await _context.Products
				.FirstOrDefaultAsync(p => p.Id == id);

			if (product == null)
			{
				throw new ArgumentException($"Product with ID {id} not found.");
			}

			var category = await _context.PersonalCompanyCategories
				.FirstOrDefaultAsync(c => c.PersonalCompanyCategoryName == productDto.PersonalCompanyCategoryName && c.Id == productDto.PersonalCompanyCategoryId);

			if (category == null)
			{
				category = new PersonalCompanyCategory
				{
					Id = Guid.NewGuid().ToString(),
					PersonalCompanyCategoryName = productDto.PersonalCompanyCategoryName,
				};

				await _context.PersonalCompanyCategories.AddAsync(category);
				await _context.SaveChangesAsync();
			}

			product.Name = productDto.Name;
			product.PersonalCompanyCategoryId = category.Id;

			_context.Products.Update(product);

			await _context.SaveChangesAsync();

			var updatedProductDto = _mapper.Map<ProductDto>(product);
			updatedProductDto.PersonalCompanyCategoryName = category.PersonalCompanyCategoryName;

			return updatedProductDto;
		}

		public async Task<List<ProductDto>> GetProductsByCategoryNameAsync(string categoryName, string companyId)
		{
			var category = await _context.PersonalCompanyCategories.FirstOrDefaultAsync(pcc => pcc.CompanyId == companyId && pcc.PersonalCompanyCategoryName == categoryName);
			var products = await _context.Products
				.Include(p => p.PersonalCompanyCategory)
				.Where(p => p.PersonalCompanyCategory.PersonalCompanyCategoryName == category.PersonalCompanyCategoryName && p.PersonalCompanyCategory.CompanyId == category.CompanyId)
				.ToListAsync();

			return _mapper.Map<List<ProductDto>>(products);
		}
	


		public async Task<bool> DeleteProductAsync(string productId)
		{
			using (var transaction = await _context.Database.BeginTransactionAsync())
			{
				try
				{

					var product = await _context.Products
						.Include(p => p.Checkouts)
						.FirstOrDefaultAsync(p => p.Id == productId);

					if (product == null)
					{
						throw new Exception("Product not found!");
					}


					var checkouts = product.Checkouts.ToList();

					if (checkouts.Any())
					{

						double totalGain = (double)checkouts.Sum(c => c.Gain);
						double totalExpense = (double)checkouts.Sum(c => c.Expense);


						var pcc = await _context.PersonalCompanyCategories
							.FirstOrDefaultAsync(c => c.Id == product.PersonalCompanyCategoryId);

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

					}

					var debtTransactions = await _context.Transactions.AsNoTracking()
					.Where(c => c.ProductId == productId)
					.ToListAsync();

					_context.Transactions.RemoveRange(debtTransactions);

					_context.Products.Remove(product);



					await _context.SaveChangesAsync();


					await transaction.CommitAsync();
					return true;
				}
				catch (Exception ex)
				{
					await transaction.RollbackAsync();
					throw new Exception("Error deleting product: " + ex.Message);
				}
			}
		}

		public async Task<List<ProductDto>> GetProductsByCompanyId(string companyId)
		{
			var products = await _context.Products
				.Where(p => p.PersonalCompanyCategory.CompanyId == companyId)
				.ToListAsync();

			return _mapper.Map<List<ProductDto>>(products);
		}
	}
}
