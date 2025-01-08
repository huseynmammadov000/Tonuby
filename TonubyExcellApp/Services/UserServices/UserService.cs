using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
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

	public async Task<UserDto> Add(string Id, UserDto user)
	{
		var existingUser = await _appDbContext.Users.Include(u => u.Debts)
			.FirstOrDefaultAsync(u => u.Id == Id);

		if (existingUser == null)
		{
			throw new Exception("User not found");
		}

		// Mevcut bank ve kart bilgilerini güncelle
		existingUser.Bank = user.Bank;
		existingUser.Card = user.Card;

		// Kullanıcıdaki mevcut borçları kontrol etmek için bir liste oluştur
		var currentDebts = existingUser.Debts.ToList();

		// Gelen borçlarla mevcut borçları eşleştir
		foreach (var newDebt in user.Debts)
		{
			var existingDebt = currentDebts.FirstOrDefault(d => d.DebtorName == newDebt.DebtorName);

			if (existingDebt != null)
			{
				// Borç varsa, miktarı güncelle
				existingDebt.DebtorAmount = newDebt.DebtorAmount;
			}
			else
			{
				// Borç yoksa, yeni borç oluştur
				var newDebtEntity = new Debt
				{
					Id = Guid.NewGuid().ToString(),
					UserId = Id,
					DebtorAmount = newDebt.DebtorAmount,
					DebtorName = newDebt.DebtorName
				};
				existingUser.Debts.Add(newDebtEntity);
				_appDbContext.Debts.Add(newDebtEntity);
			}
		}

		// Gelen DTO'da olmayan borçları sil
		var debtsToRemove = currentDebts
			.Where(d => user.Debts.All(nd => nd.DebtorName != d.DebtorName))
			.ToList();

		foreach (var debtToRemove in debtsToRemove)
		{
			existingUser.Debts.Remove(debtToRemove);
			_appDbContext.Debts.Remove(debtToRemove);
		}

		// Kullanıcı bilgilerini güncelle ve kaydet
		_appDbContext.Users.Update(existingUser);
		await _appDbContext.SaveChangesAsync();

		// Güncellenmiş kullanıcı DTO'su döndür
		var userDto = new UserDto
		{
			FullName = existingUser.FullName,
			Bank = existingUser.Bank,
			Card = existingUser.Card,
			Debts = existingUser.Debts.Select(d => new DebtDto
			{
				DebtorName = d.DebtorName,
				DebtorAmount = d.DebtorAmount,
				UserId = d.UserId
			}).ToList()
		};

		return userDto;
	}




	public async Task<UserDto> Edit(string Id, UserDto user)
	{
		var existingUser = await _appDbContext.Users.Include(u => u.Debts)
	.FirstOrDefaultAsync(u => u.Id == Id);
		if (existingUser == null)
		{
			throw new Exception("User not found");
		}

		existingUser.Bank = user.Bank;
		existingUser.Card = user.Card;

		foreach (var editDebt in user.Debts)
		{
			var existingDebt = existingUser.Debts.FirstOrDefault(d => d.DebtorName == editDebt.DebtorName);
			existingDebt.DebtorAmount = editDebt.DebtorAmount;
			existingDebt.DebtorName = editDebt.DebtorName;

		
			_appDbContext.Debts.Update(existingDebt);
		}
		_appDbContext.Users.Update(existingUser);

		await _appDbContext.SaveChangesAsync();

		var userDto = new UserDto
		{
			FullName = existingUser.FullName,
			Bank = existingUser.Bank,
			Card = existingUser.Card,
			Debts = existingUser.Debts?.Select(d => new DebtDto
			{
				DebtorName = d.DebtorName,
				DebtorAmount = d.DebtorAmount,
				UserId = d.UserId
			}).ToList()
		};

		return userDto;
	}

	public async Task<UserDto> Get()
	{
		var id = _userProvider.GetId();

		var existingUser = await _appDbContext.Users.Include(u => u.Debts)
	.FirstOrDefaultAsync(u => u.Id == id);


		var userDto = new UserDto
		{
			FullName = existingUser.FullName,
			Bank = existingUser.Bank,
			Card = existingUser.Card,
			Debts = existingUser.Debts?.Select(d => new DebtDto
			{
				DebtorName = d.DebtorName,
				DebtorAmount = d.DebtorAmount,
				UserId = d.UserId
			}).ToList()
		};

		return userDto;
	}


	public async Task<bool> Delete(string debtorName)
	{
		var id = _userProvider.GetId();

		var existingUser = await _appDbContext.Users.Include(u => u.Debts)
	.FirstOrDefaultAsync(u => u.Id == id);

		var debt = existingUser.Debts.FirstOrDefault(d => d.DebtorName == debtorName);
		if(debt == null)
		{
			throw new Exception("Debt is null");
		}

		existingUser.Debts.Remove(debt);
		_appDbContext.Debts.Remove(debt);
		await _appDbContext.SaveChangesAsync();

		return true;
	}
}
