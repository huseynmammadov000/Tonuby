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


		public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
		{



			var category = await _context.Categories.FirstOrDefaultAsync(c =>
					 c.CategoryName == productDto.CategoryName);


			if (category == null)
			{
				category = new Category
				{
					Id = Guid.NewGuid().ToString(),
					CategoryName = productDto.CategoryName
				};
				_context.Categories.Add(category);
				await _context.SaveChangesAsync();
			}

			var product = _mapper.Map<Product>(productDto);
			product.Id = Guid.NewGuid().ToString();
			product.CategoryId = category.Id;

			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();

			var result = _mapper.Map<ProductDto>(product);
			result.CategoryName = category.CategoryName;
			result.CategoryId = category.Id;

			return result;
		}





		public async Task<PaginatedListDto<ProductDto>> GetAllProductsPaginationAsync(PaginationRequest paginationRequest)
		{
			var query = _context.Products.Include(p => p.Category).AsQueryable();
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
				.Include(p => p.Category) 
				.FirstOrDefaultAsync(p => p.Id == id);

			if (product == null) return null;

			return _mapper.Map<ProductDto>(product);
		}

		public async Task<ProductDto> UpdateProductAsync(string id, ProductDto productDto)
		{
			var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
			if (product == null) throw new ArgumentException($"Product with ID {id} not found.");

			var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryName == productDto.CategoryName);
			if (category == null)
			{
				category = new Category
				{
					Id = Guid.NewGuid().ToString(),
					CategoryName = productDto.CategoryName
				};
				_context.Categories.Add(category);
				await _context.SaveChangesAsync();
			}

			_mapper.Map(productDto, product);
			product.CategoryId = category.Id;
			product.Id = id;
			//product.Category = category;
			_context.Products.Update(product);

			await _context.SaveChangesAsync();

			return _mapper.Map<ProductDto>(product);
		}

		public async Task<bool> DeleteProductAsync(string id)
		{
			var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
			if (product == null) return false;

			_context.Products.Remove(product);
			await _context.SaveChangesAsync();

			return true;
		}

	
	}
}
