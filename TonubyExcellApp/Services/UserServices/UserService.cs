using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.MoneyStorage;
using TonubyExcellApp.Models.DTOs.User;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Providers;

namespace TonubyExcellApp.Services.UserServices;

public class UserService : IUserService
{
	private readonly AppDbContext _appDbContext;
	private readonly IUserProvider _userProvider;
	public UserService(AppDbContext appDbContext, IUserProvider userProvider)
	{
		_appDbContext = appDbContext;
		_userProvider = userProvider;
	}

	public async Task<List<MoneyStorageDto>> Get(string companyId)
	{
		// Şirketi kontrol et
		var company = await _appDbContext.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
		if (company == null)
		{
			throw new Exception("Company not found.");
		}

		// Şirketin MoneyStorage kayıtlarını al
		var moneyStorages = await _appDbContext.MoneyStorages
			.Where(ms => ms.CompanyId == companyId)
			.ToListAsync();

		// MoneyStorage kayıtlarını DTO'ya dönüştür
		var moneyStorageDtos = moneyStorages.Select(ms => new MoneyStorageDto
		{
			StorageName = ms.StorageName,
			Amount = ms.Amount,
			CompanyId = ms.CompanyId,
			UserId = ms.UserId
		}).ToList();

		return moneyStorageDtos;
	}


	public async Task<(double TotalCategoryBalance, double TotalMoneyStorageBalance, double Discrepancy)> Analyze(string companyId, List<MoneyStorageDto> moneyStorages)
	{
		// Şirketi kontrol et
		var company = await _appDbContext.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
		if (company == null)
		{
			throw new Exception("Company not found");
		}

		// Mevcut MoneyStorage kayıtlarını al
		var currentMoneyStorages = await _appDbContext.MoneyStorages
			.Where(ms => ms.CompanyId == companyId)
			.ToListAsync();

		// Gelen MoneyStorage kayıtlarını işleme al
		foreach (var newMoneyStorage in moneyStorages)
		{
			var existingMoneyStorage = currentMoneyStorages
				.FirstOrDefault(ms => ms.StorageName == newMoneyStorage.StorageName);

			if (existingMoneyStorage != null)
			{
				// Eğer mevcut MoneyStorage varsa, miktarını güncelle
				existingMoneyStorage.Amount = newMoneyStorage.Amount;
				_appDbContext.MoneyStorages.Update(existingMoneyStorage);
			}
			else
			{
				// Eğer mevcut değilse, yeni bir MoneyStorage ekle
				var newMoneyStorageEntity = new MoneyStorage
				{
					Id = Guid.NewGuid().ToString(),
					StorageName = newMoneyStorage.StorageName,
					Amount = newMoneyStorage.Amount,
					CompanyId = companyId,
					UserId = "7d20651a-4150-4ad1-a03d-797ecb719822"
				};
				await _appDbContext.MoneyStorages.AddAsync(newMoneyStorageEntity);
			}
		}

		// Mevcut MoneyStorages içinde, gelen MoneyStorages'te olmayanları sil
		var moneyStoragesToRemove = currentMoneyStorages
			.Where(ms => moneyStorages.All(newMs => newMs.StorageName != ms.StorageName))
			.ToList();

		foreach (var moneyStorageToRemove in moneyStoragesToRemove)
		{
			_appDbContext.MoneyStorages.Remove(moneyStorageToRemove);
		}

		await _appDbContext.SaveChangesAsync();

		var totalCategoryBalance = (double)company.TotalBalance;

		// MoneyStorage'daki toplam bakiyeyi hesapla
		var totalMoneyStorageBalance = await _appDbContext.MoneyStorages
			.Where(ms => ms.CompanyId == companyId)
			.SumAsync(ms => ms.Amount);

		// Farkı hesapla
		var discrepancy = totalMoneyStorageBalance - totalCategoryBalance;


		// Toplamlar ve farkı döndür
		return (TotalCategoryBalance: totalCategoryBalance, TotalMoneyStorageBalance: totalMoneyStorageBalance, Discrepancy: discrepancy);
	}


}
