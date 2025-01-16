using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.MoneyTransferData;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.CompanyServices
{
	public class CompanyService : ICompanyService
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
			var company = new Company
			{
				Id = Guid.NewGuid().ToString(),
				CompanyName = companyDto.CompanyName
			};

			if (companyDto.PersonalCompanyCategoryNames != null && companyDto.PersonalCompanyCategoryNames.Any())
			{
				company.PersonalCompanyCategories = companyDto.PersonalCompanyCategoryNames.Select(name => new PersonalCompanyCategory
				{
					Id = Guid.NewGuid().ToString(),
					PersonalCompanyCategoryName = name,
					PersonalCompanyCategoryGain = 0,
					PersonalCompanyCategoryExpense = 0,
					CompanyId = company.Id,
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
				.Include(c => c.PersonalCompanyCategories)
				.ToListAsync();

			return _mapper.Map<List<CompanyDto>>(companies);
		}

		public async Task<CompanyDto> GetCompanyByIdAsync(string companyId)
		{
			var company = await _context.Companies
		.Include(c => c.PersonalCompanyCategories)
		.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi.");

			var companyDto = new CompanyDto
			{
				Id = company.Id,
				CompanyName = company.CompanyName,
				TotalBalance = company.TotalBalance,
				TotalExpense = company.TotalExpense,
				TotalIncome = company.TotalIncome,
				PersonalCompanyCategoryNames = company.PersonalCompanyCategories
					?.Select(cc => cc.PersonalCompanyCategoryName)
					.ToList()

			};

			return companyDto;
		}

		public async Task<CompanyDto> UpdateCompanyAsync(string companyId, CompanyDto companyDto)
		{
			var company = await _context.Companies
				.Include(c => c.PersonalCompanyCategories)
				.FirstOrDefaultAsync(c => c.Id == companyId);

			if (company == null)
				throw new KeyNotFoundException("Şirket tapilmadi.");

			// Şirket adını güncelle
			company.CompanyName = companyDto.CompanyName;
			var existingCategories = company.PersonalCompanyCategories ?? new List<PersonalCompanyCategory>();

			// Silinecek kategorileri belirle
			var categoriesToRemove = existingCategories
				.Where(cc => !companyDto.PersonalCompanyCategoryNames.Contains(cc.PersonalCompanyCategoryName))
				.ToList();

			// Silinecek kategorileri kaldır
			foreach (var category in categoriesToRemove)
			{
				_context.PersonalCompanyCategories.Remove(category);
			}

			if (companyDto.PersonalCompanyCategoryNames != null && companyDto.PersonalCompanyCategoryNames.Any())
			{
				// Mevcut kategorileri al


				// Eklenecek yeni kategorileri belirle
				var categoriesToAdd = companyDto.PersonalCompanyCategoryNames
					.Where(categoryName => !existingCategories.Any(cc => cc.PersonalCompanyCategoryName == categoryName))
					.ToList();

				// Yeni kategorileri oluştur ve ekle
				foreach (var categoryName in categoriesToAdd)
				{
					var newPersonalCompanyCategory = new PersonalCompanyCategory
					{
						Id = Guid.NewGuid().ToString(), // Her yeni kategori için benzersiz bir ID oluştur
						PersonalCompanyCategoryName = categoryName,
						CompanyId = company.Id,
						PersonalCompanyCategoryGain = 0,
						PersonalCompanyCategoryExpense = 0
					};

					_context.PersonalCompanyCategories.Add(newPersonalCompanyCategory);
					company.PersonalCompanyCategories.Add(newPersonalCompanyCategory); // Şirketle ilişkilendir
				}
			}

			// Şirketi güncelle
			_context.Companies.Update(company);

			// Tüm değişiklikleri kaydet
			await _context.SaveChangesAsync();

			// DTO'ya dönüştür ve döndür
			return _mapper.Map<CompanyDto>(company);
		}




		public async Task DeleteCompanyAsync(string companyId)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				// Şirkete bağlı Checkouts kayıtlarını al ve sil
				var checkouts = await _context.Checkouts
					.Where(c => c.CompanyId == companyId)
					.ToListAsync();

				_context.Checkouts.RemoveRange(checkouts);

				// Şirket kaydını al
				var company = await _context.Companies
					.Include(c => c.PersonalCompanyCategories)
						.ThenInclude(pcc => pcc.Products)
					.FirstOrDefaultAsync(c => c.Id == companyId);

				if (company == null)
					throw new KeyNotFoundException("Şirket bulunamadı.");

				// Şirketin kategorilerine ve ürünlerine bağlı ilişkileri sil
				var products = company.PersonalCompanyCategories
					.SelectMany(pcc => pcc.Products)
					.ToList();

				_context.Products.RemoveRange(products);

				_context.PersonalCompanyCategories.RemoveRange(company.PersonalCompanyCategories);

				// Şirketi sil
				_context.Companies.Remove(company);

				// Değişiklikleri kaydet ve transaction'ı tamamla
				await _context.SaveChangesAsync();
				await transaction.CommitAsync();
			}
			catch
			{
				await transaction.RollbackAsync();
				throw;
			}
		}





		//public async Task<List<CustomerDto>> GetCompanyCustomersAsync(string companyId)
		//{
		//	var company = await _context.Companies
		//		.Include(c => c.Customers)
		//		.FirstOrDefaultAsync(c => c.Id == companyId);

		//	if (company == null)
		//		throw new KeyNotFoundException("Şirket tapilmadi.");

		//	return _mapper.Map<List<CustomerDto>>(company.Customers);
		//}

		//public async Task<List<CategoryCompanyDto>> GetCompanyCategoriesAsync(string companyId)
		//{
		//	var company = await _context.Companies
		//		.Include(c => c.CategoryCompanies)
		//		.FirstOrDefaultAsync(c => c.Id == companyId);

		//	if (company == null)
		//		throw new KeyNotFoundException("Şirket tapilmadi.");

		//	return _mapper.Map<List<CategoryCompanyDto>>(company.CategoryCompanies);
		//}

		public async Task<PaginatedListDto<CompanyDto>> GetAllCompaniesPaginationAsync(PaginationRequest paginationRequest)
		{
			var query = _context.Companies
				.Include(c => c.PersonalCompanyCategories)
				.AsQueryable();

			var totalItems = await query.CountAsync();

			var companies = await query
				.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
				.Take(paginationRequest.PageSize)
				.ToListAsync();

			var companyDtos = companies.Select(company => new CompanyDto
			{
				Id = company.Id,
				CompanyName = company.CompanyName,
				PersonalCompanyCategoryNames = company.PersonalCompanyCategories?.Select(cc => cc.PersonalCompanyCategoryName).ToList()
			}).ToList();

			var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

			return new PaginatedListDto<CompanyDto>(companyDtos, paginationMeta);
		}

		//public async Task<List<CategoryCompanyDto>> GetCompanyCategoryMonthlyReport(string companyId, int year, int month)
		//{
		//	var categoryCompanies = await _context.CategoryCompanies
		//		.Where(cc => cc.CompanyId == companyId)
		//		.Include(cc => cc.DailySales)
		//		.ToListAsync();




		//	if (categoryCompanies == null || categoryCompanies.Count == 0)
		//	{
		//		throw new KeyNotFoundException("Bu şirkete aid kategoriyalar tapilmadi.");
		//	}

		//	return categoryCompanies.Select(categoryCompany =>
		//	{
		//		var allDailySales = categoryCompany.DailySales.ToList();

		//		var monthlyDailySales = allDailySales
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

		public async Task<bool> MoneyTransferAsync(MoneyTransferDto moneyTransferDto)
		{
			var company1 = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyName == moneyTransferDto.CompanyName1);
			var company2 = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyName == moneyTransferDto.CompanyName2);

			if (company1.TotalBalance < moneyTransferDto.Amount)
			{
				return false;
			}
			company2.TotalBalance += moneyTransferDto.Amount;
			company2.TotalIncome += moneyTransferDto.Amount;

			company1.TotalBalance -= moneyTransferDto.Amount;
			company1.TotalExpense -= moneyTransferDto.Amount;


			var moneyTransferData = new MoneyTransferData
			{
				SenderCompany = company1.CompanyName,
				SenderCompanyId = company1.Id,
				ReceiverCompany = company2.CompanyName,
				ReceiverCompanyId = company2.Id,
				Amount = moneyTransferDto.Amount,
				DateTime = DateTime.UtcNow,
			};

			await _context.MoneyTransferDatas.AddAsync(moneyTransferData);

			_context.Companies.Update(company1);
			_context.Companies.Update(company2);

			await _context.SaveChangesAsync();
			return true;

		}

		public async Task<PaginatedListDto<MoneyTransferDataDto>> GetMoneyTransferDatas(string companyId, PaginationRequest paginationRequest)
		{
			var query = _context.MoneyTransferDatas
	.Where(m => m.ReceiverCompanyId == companyId || m.SenderCompanyId == companyId);


			var totalCount = await query.CountAsync();

			var moneyTransfers = await query
				.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
				.Take(paginationRequest.PageSize)
				.ToListAsync();

			var moneyTransferDtos = _mapper.Map<List<MoneyTransferDataDto>>(moneyTransfers);


			var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalCount);

			return new PaginatedListDto<MoneyTransferDataDto>(moneyTransferDtos, paginationMeta);
		}

		public async Task<PaginatedListDto<MoneyTransferDataDto>> GetMoneyTransferDataByDateRangeAsync(string companyId, DateTime startDate, DateTime endDate, PaginationRequest paginationRequest)
		{
			// Tarih aralığına göre filtreleme yapılıyor
			var query = _context.MoneyTransferDatas
				.Where(m => (m.ReceiverCompanyId == companyId || m.SenderCompanyId == companyId) && m.DateTime >= startDate && m.DateTime <= endDate);

			var totalCount = await query.CountAsync();

			var moneyTransfers = await query
				.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
				.Take(paginationRequest.PageSize)
				.ToListAsync();

			var moneyTransferDtos = _mapper.Map<List<MoneyTransferDataDto>>(moneyTransfers);

			var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalCount);

			return new PaginatedListDto<MoneyTransferDataDto>(moneyTransferDtos, paginationMeta);
		}

		public async Task<List<PersonalCompanyCategoryDto>> GetAllPersonalCompanyCategoriesByCompany(string companyId)
		{
			var categories = await _context.PersonalCompanyCategories
	  .Where(pcc => pcc.CompanyId == companyId)
	  .ToListAsync();

			var categoryDtos = _mapper.Map<List<PersonalCompanyCategoryDto>>(categories);

			return categoryDtos;
		}

		public Task<List<CategoryCompanyDto>> GetCompanyCategoryMonthlyReport(string companyId, int year, int month)
		{
			throw new NotImplementedException();
		}
	}
}

