using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
				throw new ArgumentException("Kategori adı boş olamaz.");
			}

			var category = await _context.PersonalCompanyCategories.FirstOrDefaultAsync(c =>
				c.PersonalCompanyCategoryName == productDto.PersonalCompanyCategoryName);

			if (category == null)
			{
				category = new PersonalCompanyCategory
				{
					Id = Guid.NewGuid().ToString(),
					PersonalCompanyCategoryName = productDto.PersonalCompanyCategoryName
				};
				_context.PersonalCompanyCategories.Add(category);
				await _context.SaveChangesAsync();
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
				.OrderByDescending(p=> p.CreatedTime)				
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
				.FirstOrDefaultAsync(c => c.PersonalCompanyCategoryName == productDto.PersonalCompanyCategoryName);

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
		public async Task<bool> DeleteProductAsync(string id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				var checkouts = await _context.Checkouts
					.Include(c=> c.Company)
					.Where(c => c.ProductId == id)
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
					if (checkout.Company != null)
					{
						
						checkout.Company.TotalIncome -= (double)checkout.Gain;
						checkout.Company.TotalExpense -= (double)checkout.Expense;
						checkout.Company.TotalBalance -= ((double)checkout.Gain - (double)checkout.Expense);

						_context.Companies.Update(checkout.Company);
					}
				}
				_context.Checkouts.RemoveRange(checkouts);

				var product = await _context.Products.FindAsync(id);
				if (product != null)
				{
					_context.Products.Remove(product);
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

	
	}
}
