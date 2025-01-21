using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Auth;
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

	public async Task<bool> ChangePasswordAsync(ChangePasswordRequest model)
	{
		var userId = _userProvider.GetId();
		var user = await _appDbContext.Users.FindAsync(userId); 
		if (user == null)
		{
			throw new InvalidOperationException("User not found.");
		}

		if (!VerifyPasswordHash(model.CurrentPassword, user.PasswordHash))
		{
			throw new InvalidOperationException("Current password is incorrect.");
		}

		if (model.NewPassword != model.ConfirmPassword)
		{
			throw new InvalidOperationException("New password and confirm password do not match.");
		}

		user.PasswordHash = HashPassword(model.NewPassword);

		_appDbContext.Users.Update(user);
		await _appDbContext.SaveChangesAsync();

		return true;
	}


	private bool VerifyPasswordHash(string password, string storedHash)
	{
		var hashOfInput = HashPassword(password);
		return hashOfInput == storedHash;
	}


	private string HashPassword(string password)
	{
		using (var sha256 = System.Security.Cryptography.SHA256.Create())
		{
			var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
			return Convert.ToBase64String(hashedBytes);
		}
	}


	public async Task<bool> ChangeUsernameAsync(ChangeUsernameRequest model)
	{
		var userId = _userProvider.GetId();

		if (userId == null)
		{
			throw new Exception("");
		}

		var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);

		if (user == null)
		{
			throw new Exception("User not found");

		}

		user.FullName = model.NewUsername;

		_appDbContext.Users.Update(user);
		await _appDbContext.SaveChangesAsync();
		return true;
	}
}
