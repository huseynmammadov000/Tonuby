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
			// Şirkete ait ürünleri ve bu ürünlere ait belirli tarih aralığındaki satışları getirin
			var salesReport = await _context.Checkouts
		   .Where(c => c.DateTime >= startDate && c.DateTime <= endDate) // Tarih aralığını filtrele
		   .Where(c => c.Product.PersonalCompanyCategory.CompanyId == companyId) // Şirketi filtrele
		   .GroupBy(c => c.Product.Name) // Ürün adlarına göre grupla
		   .Select(group => new ProductSalesDto
		   {
			   ProductName = group.Key, // Ürün adı
			   SalesCount = group.Count() // Satış sayısı
		   })
		   .OrderByDescending(p => p.SalesCount) // Satış sayısına göre sırala
		   .ToListAsync();

			return salesReport;
		}

		public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
		{
			// Kategori adı kontrolü
			if (string.IsNullOrWhiteSpace(productDto.PersonalCompanyCategoryName))
			{
				throw new ArgumentException("Kategori adı boş olamaz.");
			}

			// Kategori ismine göre mevcut bir kategori kontrolü
			var category = await _context.PersonalCompanyCategories.FirstOrDefaultAsync(c =>
				c.PersonalCompanyCategoryName == productDto.PersonalCompanyCategoryName);

			// Eğer kategori yoksa, yeni kategori oluştur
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

			// Ürünü DTO'dan Entity'ye mapleme
			var product = _mapper.Map<Product>(productDto);
			product.Id = Guid.NewGuid().ToString();

			// Kategori ID'yi ürün ile ilişkilendir
			product.PersonalCompanyCategoryId = category.Id;

			// Ürünü ekle
			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();

			// Sonuç DTO'su döndür
			var result = _mapper.Map<ProductDto>(product);
			result.PersonalCompanyCategoryName = category.PersonalCompanyCategoryName;
			result.PersonalCompanyCategoryId = category.Id;

			return result;
		}






		public async Task<PaginatedListDto<ProductDto>> GetAllProductsPaginationAsync(PaginationRequest paginationRequest)
		{
			var query = _context.Products.Include(p => p.PersonalCompanyCategory).AsQueryable();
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
			// Mevcut ürünü veritabanından al
			var product = await _context.Products
				.FirstOrDefaultAsync(p => p.Id == id);

			if (product == null)
			{
				throw new ArgumentException($"Product with ID {id} not found.");
			}

			// Kategori kontrolü
			var category = await _context.PersonalCompanyCategories
				.FirstOrDefaultAsync(c => c.PersonalCompanyCategoryName == productDto.PersonalCompanyCategoryName);

			if (category == null)
			{
				// Kategori bulunamazsa yeni kategori oluştur
				category = new PersonalCompanyCategory
				{
					Id = Guid.NewGuid().ToString(),
					PersonalCompanyCategoryName = productDto.PersonalCompanyCategoryName,
				};

				await _context.PersonalCompanyCategories.AddAsync(category);
				await _context.SaveChangesAsync(); // Kategori ekleniyor
			}

			// Ürün güncellemesi
			product.Name = productDto.Name;
			product.PersonalCompanyCategoryId = category.Id; // Ürünle ilişki kuruluyor

			_context.Products.Update(product); // Ürünü güncelle

			await _context.SaveChangesAsync(); // Veritabanına değişiklikleri kaydet

			// Güncellenmiş ürün bilgilerini DTO'ya mapleyip döndür
			var updatedProductDto = _mapper.Map<ProductDto>(product);
			updatedProductDto.PersonalCompanyCategoryName = category.PersonalCompanyCategoryName;

			return updatedProductDto;
		}

		public async Task<List<ProductDto>> GetProductsByCategoryNameAsync(string categoryName)
		{
			// Yeni metodun implementasyonu
			var products = await _context.Products
				.Include(p => p.PersonalCompanyCategory)
				.Where(p => p.PersonalCompanyCategory.PersonalCompanyCategoryName == categoryName)
				.ToListAsync();

			return _mapper.Map<List<ProductDto>>(products);
		}
		public async Task<bool> DeleteProductAsync(string id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				// İlişkili Checkouts kayıtlarını al
				var checkouts = await _context.Checkouts
					.Include(c=> c.Company)
					.Where(c => c.ProductId == id)
					.ToListAsync();

				foreach (var checkout in checkouts)
				{
					if (checkout.Company != null)
					{
						// Şirketin TotalGain ve TotalExpense değerlerini güncelliyoruz
						checkout.Company.TotalIncome -= (double)checkout.Gain;
						checkout.Company.TotalExpense -= (double)checkout.Expense;
						checkout.Company.TotalBalance -= ((double)checkout.Gain - (double)checkout.Expense);

						// Şirket güncelleme
						_context.Companies.Update(checkout.Company);
					}
				}
				_context.Checkouts.RemoveRange(checkouts);

				// Ürünü sil
				var product = await _context.Products.FindAsync(id);
				if (product != null)
				{
					_context.Products.Remove(product);
				}

				// Değişiklikleri kaydet ve transaction'ı commit et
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
