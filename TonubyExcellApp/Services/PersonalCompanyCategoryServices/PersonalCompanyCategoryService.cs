using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.PersonalCompanyCategoryServices
{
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
			// Şirket ID'sine ve tarih aralığına göre kategorileri alıyoruz
			var categories = await _context.PersonalCompanyCategories
				.Include(pcc => pcc.DailySales) // DailySales ile birlikte getir
				.Where(pcc => pcc.CompanyId == companyId)
				.ToListAsync();

			// Her kategori için DailySales'leri tarih aralığına göre filtreliyoruz
			foreach (var category in categories)
			{
				category.DailySales = category.DailySales
					.Where(ds => ds.Date >= startDate && ds.Date <= endDate)
					.ToList();
			}

			// Kategorileri DTO'ya dönüştürüyoruz
			var categoryDtos = _mapper.Map<List<PersonalCompanyCategoryDto>>(categories);

			return categoryDtos;
		}


		public async Task<PersonalCompanyCategoryDto> CreatePersonalCompanyCategoryAsync(PersonalCompanyCategoryDto personalCompanyCategoryDto)
		{
			// Kategori ismine göre var olan bir kategori kontrol ediliyor
			var isCategoryExists = await _context.PersonalCompanyCategories
				.AnyAsync(pcc =>
					pcc.PersonalCompanyCategoryName == personalCompanyCategoryDto.PersonalCompanyCategoryName);

			if (isCategoryExists)
			{
				throw new InvalidOperationException($"Kategori adı '{personalCompanyCategoryDto.PersonalCompanyCategoryName}' zaten mevcut.");
			}

			// Şirket adını kullanarak şirketi bulma
			var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyName == personalCompanyCategoryDto.CompanyName);
			if (company == null)
			{
				throw new InvalidOperationException($"Adı '{personalCompanyCategoryDto.CompanyName}' olan şirket bulunamadı.");
			}

			// DTO'dan Entity'ye mapleme işlemi
			var personalCompanyCategory = _mapper.Map<PersonalCompanyCategory>(personalCompanyCategoryDto);
			personalCompanyCategory.Id = Guid.NewGuid().ToString(); // Yeni bir ID oluşturuluyor
			personalCompanyCategory.CompanyId = company.Id; // Şirket ID'sini ilişkilendiriyoruz

			// Yeni kategori ekleniyor
			await _context.PersonalCompanyCategories.AddAsync(personalCompanyCategory);
			await _context.SaveChangesAsync();

			// Eklenen kategori DTO olarak geri döndürülüyor
			return _mapper.Map<PersonalCompanyCategoryDto>(personalCompanyCategory);
		}




		public async Task<bool> DeletePersonalCompanyCategoryAsync(string id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				// Kategoriye bağlı ürünleri al
				var products = await _context.Products
					.Where(p => p.PersonalCompanyCategoryId == id)
					.ToListAsync();

				foreach (var product in products)
				{
					// Ürünlere bağlı checkouts'ları al
					var checkouts = await _context.Checkouts
						.Where(c => c.ProductId == product.Id)
						.ToListAsync();

					foreach (var checkout in checkouts)
					{
						if (!string.IsNullOrEmpty(checkout.CompanyId))
						{
							// Şirketi önce Local olarak kontrol et
							var company = _context.Companies.Local.FirstOrDefault(c => c.Id == checkout.CompanyId);

							if (company == null)
							{
								// Eğer Local'de yoksa veritabanından yükle
								company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == checkout.CompanyId);
							}

							if (company != null)
							{
								// Şirketin toplam değerlerini güncelle
								company.TotalIncome -= (double)checkout.Gain;
								company.TotalExpense -= (double)checkout.Expense;
								company.TotalBalance -= ((double)checkout.Gain - (double)checkout.Expense);

								_context.Companies.Update(company);
							}
						}
					}

					// Checkouts'ları sil
					_context.Checkouts.RemoveRange(checkouts);

					// Ürünü sil
					_context.Products.Remove(product);
				}

				// Kategoriyi al
				var category = await _context.PersonalCompanyCategories.FindAsync(id);
				if (category != null)
				{
					// Şirketi önce Local olarak kontrol et
					var company = _context.Companies.Local.FirstOrDefault(c => c.Id == category.CompanyId);

					if (company == null)
					{
						// Eğer Local'de yoksa veritabanından yükle
						company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == category.CompanyId);
					}

					if (company != null)
					{
						// Şirketin toplam değerlerini güncelle
						company.TotalIncome -= (double)category.PersonalCompanyCategoryGain;
						company.TotalExpense -= (double)category.PersonalCompanyCategoryExpense;
						company.TotalBalance -= ((double)category.PersonalCompanyCategoryGain - (double)category.PersonalCompanyCategoryExpense);

						_context.Companies.Update(company);
					}

					// Kategoriyi sil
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
			// Belirtilen şirkete ait tüm kategoriler
			var categories = await _context.PersonalCompanyCategories
				.Where(c => c.CompanyId == companyId)
				.ToListAsync();

			var categorySummary = new List<CategorySummary>();

			foreach (var category in categories)
			{
				// Seçilen tarih aralığında bu kategoriye ait günlük satışlar
				var dailySales = await _context.DailySales
					.Where(ds => ds.PersonalCompanyCategoryId == category.Id &&
								 ds.Date >= startDate &&
								 ds.Date <= endDate)
					.ToListAsync();

				// Kategori bazında toplam gelir, gider ve satış hesaplama
				var totalSales = dailySales.Sum(ds => ds.SalesCount); // Toplam satışlar
				var totalGain = dailySales.Sum(ds => ds.TotalGain);   // Toplam gelir
				var totalExpense = dailySales.Sum(ds => ds.TotalExpense); // Toplam gider
				var netProfit = totalGain - totalExpense; // Net kar

				categorySummary.Add(new CategorySummary
				{
					CategoryId = category.Id,
					CategoryName = category.PersonalCompanyCategoryName,
					TotalSales = totalSales, // Toplam satışlar
					TotalGain = totalGain,   // Toplam gelir
					TotalExpense = totalExpense, // Toplam gider
					NetProfit = netProfit    // Net kar
				});
			}

			return categorySummary;
		}



		public async Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoriesByCompanyIdAsync(string companyId)
		{
			// Yeni metodun implementasyonu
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
			// İlgili kategori kaydını veritabanından alıyoruz
			var category = await _context.PersonalCompanyCategories
				.Include(c => c.Company) // Şirket bilgilerini de almak için
				.FirstOrDefaultAsync(c => c.Id == id);

			if (category == null)
				throw new KeyNotFoundException("Kategori tapılmadı.");

			// Eğer yeni bir şirket adı girilmişse
			if (!string.IsNullOrWhiteSpace(personalCompanyCategoryDto.CompanyName))
			{
				// Şirketi veritabanında kontrol et
				var company = await _context.Companies
					.FirstOrDefaultAsync(c => c.CompanyName == personalCompanyCategoryDto.CompanyName);

				if (company == null)
				{
					// Şirket yoksa yeni bir şirket oluştur
					company = new Company
					{
						Id = Guid.NewGuid().ToString(),
						CompanyName = personalCompanyCategoryDto.CompanyName,
						PersonalCompanyCategories = new List<PersonalCompanyCategory>()
					};

					// Yeni şirketi veritabanına ekle
					_context.Companies.Add(company);
					await _context.SaveChangesAsync();
				}

				// Kategoriyi yeni şirkete bağla
				category.CompanyId = company.Id;
				category.Company = company;
			}

			// Kategori bilgilerini güncelle
			category.PersonalCompanyCategoryName = personalCompanyCategoryDto.PersonalCompanyCategoryName
				?? category.PersonalCompanyCategoryName;

			// Değişiklikleri kaydet
			_context.PersonalCompanyCategories.Update(category);
			await _context.SaveChangesAsync();

			// Güncellenen DTO'yu döndür
			return new UpdatePersonalCompanyCategoryDto
			{
				PersonalCompanyCategoryName = category.PersonalCompanyCategoryName,
				CompanyName = category.Company?.CompanyName
			};
		}

		public Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyReport(string companyId, int year, int month)
		{
			throw new NotImplementedException();
		}

		public Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyIncomeAndExpenseAsync(string companyId, int year, int month)
		{
			throw new NotImplementedException();
		}


		//public async Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyReport(string companyId, int year, int month)
		//{
		//	// Şirkete ait PersonalCompanyCategory'leri ve DailySales'lerini getiriyoruz
		//	var personalCompanyCategories = await _context.PersonalCompanyCategories
		//		.Where(pcc => pcc.CompanyId == companyId)
		//		.Include(pcc => pcc.DailySales) // DailySales ile ilişkiyi yüklüyoruz
		//		.ToListAsync();

		//	// Eğer kategori bulunmazsa hata fırlatılıyor
		//	if (personalCompanyCategories == null || personalCompanyCategories.Count == 0)
		//	{
		//		throw new KeyNotFoundException("Bu şirkete ait PersonalCompanyCategory bulunamadı.");
		//	}

		//	// Kategorileri dönüştürüyoruz
		//	return personalCompanyCategories.Select(personalCompanyCategory =>
		//	{
		//		// Belirtilen yıl ve aya ait günlük satış verilerini filtrele
		//		var monthlyDailySales = personalCompanyCategory.DailySales
		//			.Where(ds => ds.Year == year && ds.Month == month)
		//			.ToList();

		//		// Ay içindeki tüm günler için satışları hesapla
		//		var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
		//		{
		//			var daySales = monthlyDailySales.FirstOrDefault(ds => ds.Day == day);
		//			return new DailySalesDto
		//			{
		//				Day = day,
		//				SalesCount = daySales?.SalesCount ?? 0 // Eğer o gün için satış yoksa 0 döndür
		//			};
		//		}).ToList();

		//		// DTO'ya dönüştür
		//		return new PersonalCompanyCategoryDto
		//		{
		//			Id = personalCompanyCategory.Id,
		//			PersonalCompanyCategoryName = personalCompanyCategory.PersonalCompanyCategoryName,
		//			DailySales = dailySales,
		//			PersonalCompanyCategoryGain = personalCompanyCategory.PersonalCompanyCategoryGain ?? 0,
		//			PersonalCompanyCategoryExpense = personalCompanyCategory.PersonalCompanyCategoryExpense ?? 0
		//		};
		//	}).ToList();
		//}


		//public async Task<List<PersonalCompanyCategoryDto>> GetPersonalCompanyCategoryMonthlyIncomeAndExpenseAsync(string companyId, int year, int month)
		//{
		//	// Belirtilen yıl ve aya ait tüm Checkout'ları alıyoruz
		//	var monthlyCheckouts = await _context.Checkouts
		//		.Where(co => co.DateTime.HasValue &&
		//					 co.DateTime.Value.Year == year &&
		//					 co.DateTime.Value.Month == month &&
		//					 co.CompanyId == companyId) // Şirket filtrelemesi
		//		.ToListAsync();

		//	// Şirkete ait PersonalCompanyCategory'leri alıyoruz
		//	var personalCompanyCategories = await _context.PersonalCompanyCategories
		//		.Where(pcc => pcc.CompanyId == companyId)
		//		.Include(pcc => pcc.DailySales) // Günlük satışları dahil ediyoruz
		//		.ToListAsync();

		//	// DTO listesi oluşturuluyor
		//	var personalCompanyCategoryDtos = personalCompanyCategories.Select(personalCompanyCategory =>
		//	{
		//		// İlgili Checkout'ları filtreliyoruz
		//		var relatedCheckouts = monthlyCheckouts
		//			.Where(co => co.PersonalCompanyCategoryId == personalCompanyCategory.Id)
		//			.ToList();

		//		// Günlük satışları hesaplıyoruz
		//		var dailySales = Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day =>
		//		{
		//			var daySales = relatedCheckouts
		//				.Where(co => co.DateTime.HasValue && co.DateTime.Value.Day == day);

		//			return new DailySalesDto
		//			{
		//				Day = day,
		//				SalesCount = daySales.Count() // Günlük satış sayısı
		//			};
		//		}).ToList();

		//		// Toplam gelir ve gider hesaplanıyor
		//		var totalGain = relatedCheckouts.Sum(co => co.Gain ?? 0);
		//		var totalExpense = relatedCheckouts.Sum(co => co.Expense ?? 0);

		//		// DTO'yu oluşturuyoruz
		//		return new PersonalCompanyCategoryDto
		//		{
		//			Id = personalCompanyCategory.Id,
		//			PersonalCompanyCategoryName = personalCompanyCategory.PersonalCompanyCategoryName,
		//			DailySales = dailySales,
		//			PersonalCompanyCategoryGain = totalGain,
		//			PersonalCompanyCategoryExpense = totalExpense
		//		};
		//	}).ToList();

		//	return personalCompanyCategoryDtos;
		//}

	}
}
