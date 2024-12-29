using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Auth;
using TonubyExcellApp.Services.AuthServices;

namespace TonubyExcellApp.Controllers;


[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest model)
    {
        try
        {
            var result = await _authService.RegisterAsync(model);
            return Ok(result);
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

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
    {
        var response = await _authService.LoginAsync(model);
        if (response == null) return Unauthorized("Invalid email or password.");

        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest model)
    {
        var response = await _authService.RefreshTokenAsync(model);
        if (response == null) return Unauthorized("Invalid or expired refresh token.");

        return Ok(response);
    }
}
