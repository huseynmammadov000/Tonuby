using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
	[HttpPost("add")]
	public async Task<IActionResult> Add([FromBody] UserDto user)
	{
		var id = _userProvider.GetId();

		var result = await _userService.Add(id, user);
		return Ok(result);

	}

	// Edit an existing user
	[HttpPut("edit")]
	public async Task<IActionResult> Edit( [FromBody] UserDto user)
	{
		var id =  _userProvider.GetId();

		var result = await _userService.Edit(id, user);
		return Ok(result);
	}

	// Get user by ID
	[HttpGet("get")]
	public async Task<IActionResult> Get()
	{

		var result = await _userService.Get();
		return Ok(result);
	}

	[HttpDelete("delete")]
	public async Task<IActionResult> Delete([FromQuery] string debtorName)
	{

		var result = await _userService.Delete(debtorName);
		return Ok(result);
	}
}
