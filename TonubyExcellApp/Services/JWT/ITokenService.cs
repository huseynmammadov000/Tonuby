using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.JWT;

public interface ITokenService
{
    string GenerateToken(User user);
}
