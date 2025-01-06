using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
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
			// Yeni şirket oluştur
			var company = new Company
			{
				Id = Guid.NewGuid().ToString(),
				CompanyName = companyDto.CompanyName
			};

			// CategoryCompanies varsa ekle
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
		.Include(c => c.CategoryCompanies) // İlişkili CategoryCompanies'i dahil et
		.FirstOrDefaultAsync(c => c.Id == companyId);

			// Şirket bulunamazsa hata fırlat
			if (company == null)
				throw new KeyNotFoundException("Şirket bulunamadı.");

			// DTO'yu oluştur
			var companyDto = new CompanyDto
			{
				Id = company.Id,
				CompanyName = company.CompanyName,
				CategoryCompanyNames = company.CategoryCompanies
					?.Select(cc => cc.CategoryCompanyName) // Sadece CategoryCompanyName bilgisi
					.ToList()
			};

			return companyDto;
		}

		public async Task<CompanyDto> UpdateCompanyAsync(string companyId, CompanyDto companyDto)
		{
			// Verilen ID'ye sahip şirketi veritabanından yükle
			var company = await _context.Companies
				.Include(c => c.CategoryCompanies) // Kategorileri yükle
				.FirstOrDefaultAsync(c => c.Id == companyId);

			// Şirket bulunamazsa hata fırlat
			if (company == null)
				throw new KeyNotFoundException("Şirket bulunamadı.");

			// Şirket adını güncelle
			company.CompanyName = companyDto.CompanyName;

			// Mevcut kategorilerle DTO'dan gelen kategorileri karşılaştır
			if (companyDto.CategoryCompanyNames != null && companyDto.CategoryCompanyNames.Any())
			{
				// Mevcut kategoriler
				var existingCategories = company.CategoryCompanies ?? new List<CategoryCompany>();

				// DTO'da olmayan kategorileri bul ve kaldır
				var categoriesToRemove = existingCategories
					.Where(cc => !companyDto.CategoryCompanyNames.Contains(cc.CategoryCompanyName))
					.ToList();

				foreach (var category in categoriesToRemove)
				{
					company.CategoryCompanies.Remove(category);
					_context.CategoryCompanies.Remove(category);
				}

				// DTO'da olup mevcutta olmayan kategorileri ekle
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

					// Yeni kategori ekle
					company.CategoryCompanies.Add(newCategoryCompany);
					_context.CategoryCompanies.Add(newCategoryCompany);
					
					await _context.SaveChangesAsync();

				}

			}

			// Güncellenen şirket nesnesini veritabanına kaydet
			await _context.SaveChangesAsync();

			// Güncellenen veriyi DTO'ya dönüştür ve döndür
			return _mapper.Map<CompanyDto>(company);
		}


		public async Task DeleteCompanyAsync(string companyId)
		{
			var company = await _context.Companies.FindAsync(companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket bulunamadı.");

			_context.Companies.Remove(company);
			await _context.SaveChangesAsync();
		}

		public async Task<List<CustomerDto>> GetCompanyCustomersAsync(string companyId)
		{
			var company = await _context.Companies
				.Include(c => c.Customers)
				.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket bulunamadı.");

			return _mapper.Map<List<CustomerDto>>(company.Customers);
		}

		public async Task<List<CategoryCompanyDto>> GetCompanyCategoriesAsync(string companyId)
		{
			var company = await _context.Companies
				.Include(c => c.CategoryCompanies)
				.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket bulunamadı.");

			return _mapper.Map<List<CategoryCompanyDto>>(company.CategoryCompanies);
		}

		public async Task<PaginatedListDto<CompanyDto>> GetAllCompaniesPaginationAsync(PaginationRequest paginationRequest)
		{
			// Şirketleri ve ilişkili CategoryCompanies verilerini dahil ederek sorgula
			var query = _context.Companies
				.Include(c => c.CategoryCompanies) // CategoryCompanies'i dahil et
				.AsQueryable();

			// Toplam öğe sayısını al
			var totalItems = await query.CountAsync();

			// Sayfalama işlemi
			var companies = await query
				.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
				.Take(paginationRequest.PageSize)
				.ToListAsync();

			// DTO'yu oluştur
			var companyDtos = companies.Select(company => new CompanyDto
			{
				Id = company.Id,
				CompanyName = company.CompanyName,
				CategoryCompanyNames = company.CategoryCompanies?.Select(cc => cc.CategoryCompanyName).ToList() // Sadece isimleri al
			}).ToList();

			// Sayfalama meta verilerini ayarla
			var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

			// DTO'yu döndür
			return new PaginatedListDto<CompanyDto>(companyDtos, paginationMeta);
		}

		public async Task<List<CategoryCompanyDto>> GetCompanyCategoryMonthlyReport(string companyId, int year, int month)
		{
			// Şirketin kategorilerini al
			var categoryCompanies = await _context.CategoryCompanies
				.Where(cc => cc.CompanyId == companyId)
				.Include(cc => cc.DailySales)
				.ToListAsync();

			// Debugging için log ekleyin
			Console.WriteLine($"CompanyId: {companyId}");
			Console.WriteLine($"Found Categories: {categoryCompanies.Count}");
			foreach (var category in categoryCompanies)
			{
				Console.WriteLine($"CategoryCompanyName: {category.CategoryCompanyName}, CompanyId: {category.CompanyId}");
			}

			// Eğer hiç kategori bulunamazsa hata fırlat
			if (categoryCompanies == null || categoryCompanies.Count == 0)
			{
				throw new KeyNotFoundException("Bu şirkete ait kategoriler bulunamadı.");
			}

			// İlgili yıl ve aya göre DailySales verilerini filtrele
			return categoryCompanies.Select(categoryCompany =>
			{
				// Tüm DailySales'i kontrol et
				var allDailySales = categoryCompany.DailySales.ToList();

				// Yıl ve aya göre filtrele
				var monthlyDailySales = allDailySales
					.Where(ds => ds.Year == year && ds.Month == month)
					.ToList();

				Console.WriteLine($"Category: {categoryCompany.CategoryCompanyName}, Total Sales: {monthlyDailySales.Count}");

				// Günlük satış verilerini DTO'ya dönüştür
				var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
				{
					var daySales = monthlyDailySales.FirstOrDefault(ds => ds.Day == day);
					return new DailySalesDto
					{
						Day = day,
						SalesCount = daySales?.SalesCount ?? 0 // Günlük satış yoksa 0
					};
				}).ToList();

				// Aylık toplam kazanç ve gideri doğrudan al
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

