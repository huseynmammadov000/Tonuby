using TonubyExcellApp.Models.DTOs.Auth;

namespace TonubyExcellApp.Services.AuthServices;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterRequest request);
    Task<TokenResponse> LoginAsync(LoginRequest request);
    Task<TokenResponse?> RefreshTokenAsync(RefreshRequest request);
}
