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
		var company = await _appDbContext.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
		if (company == null)
		{
			throw new Exception("Company not found.");
		}

		var moneyStorages = await _appDbContext.MoneyStorages
			.Where(ms => ms.CompanyId == companyId)
			.ToListAsync();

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
		var company = await _appDbContext.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
		if (company == null)
		{
			throw new Exception("Company not found");
		}

		var currentMoneyStorages = await _appDbContext.MoneyStorages
			.Where(ms => ms.CompanyId == companyId)
			.ToListAsync();

		foreach (var newMoneyStorage in moneyStorages)
		{
			var existingMoneyStorage = currentMoneyStorages
				.FirstOrDefault(ms => ms.StorageName == newMoneyStorage.StorageName);

			if (existingMoneyStorage != null)
			{
				existingMoneyStorage.Amount = newMoneyStorage.Amount;
				_appDbContext.MoneyStorages.Update(existingMoneyStorage);
			}
			else
			{
				var newMoneyStorageEntity = new MoneyStorage
				{
					Id = Guid.NewGuid().ToString(),
					StorageName = newMoneyStorage.StorageName,
					Amount = newMoneyStorage.Amount,
					CompanyId = companyId,
					UserId = _userProvider.GetId(),
				};
				await _appDbContext.MoneyStorages.AddAsync(newMoneyStorageEntity);
			}
		}

		var moneyStoragesToRemove = currentMoneyStorages
			.Where(ms => moneyStorages.All(newMs => newMs.StorageName != ms.StorageName))
			.ToList();

		foreach (var moneyStorageToRemove in moneyStoragesToRemove)
		{
			_appDbContext.MoneyStorages.Remove(moneyStorageToRemove);
		}

		await _appDbContext.SaveChangesAsync();

		var totalCategoryBalance = (double)company.TotalBalance;

		var totalMoneyStorageBalance = await _appDbContext.MoneyStorages
			.Where(ms => ms.CompanyId == companyId)
			.SumAsync(ms => ms.Amount);

		var discrepancy = totalMoneyStorageBalance - totalCategoryBalance;


		return (TotalCategoryBalance: totalCategoryBalance, TotalMoneyStorageBalance: totalMoneyStorageBalance, Discrepancy: discrepancy);
	}


}
