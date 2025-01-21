using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Auth;
using TonubyExcellApp.Models.DTOs.MoneyStorage;
using TonubyExcellApp.Models.DTOs.User;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Providers;
using TonubyExcellApp.Services.UserServices;

namespace TonubyExcellApp.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class UserController : ControllerBase
{
	private readonly IUserService _userService;
	private readonly IUserProvider _userProvider;

	public UserController(IUserService userService, IUserProvider userProvider)
	{
		_userService = userService;
		_userProvider = userProvider;
	}

	// Add a new user
	[HttpGet("money-storage/{companyId}")]
	public async Task<IActionResult> Get(string companyId)
	{
		var result = await _userService.Get(companyId);
		return Ok(result);
	}

	[HttpPost("analyze/{companyId}")]
	public async Task<IActionResult> Analyze(string companyId, List<MoneyStorageDto> moneyStorages)
	{
		var result = await _userService.Analyze(companyId,moneyStorages);
		return Ok(new
		{
			TotalCategoryBalance = result.TotalCategoryBalance,
			TotalMoneyStorageBalance = result.TotalMoneyStorageBalance,
			Discrepancy = result.Discrepancy
		});
	}

	[HttpPost("change-username")]
	public async Task<IActionResult> ChangeUsername([FromBody] ChangeUsernameRequest model)
	{
		try
		{
			var result = await _userService.ChangeUsernameAsync(model);
			if (!result) return BadRequest("Username change failed.");

			return Ok(true);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
	[HttpPost("change-password")]
	public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest model)
	{
		try
		{
			var result = await _userService.ChangePasswordAsync(model);
			if (!result)
			{
				return BadRequest("Password change failed.");
			}

			return Ok(true);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest("An unexpected error occurred.");
		}
	}


}
