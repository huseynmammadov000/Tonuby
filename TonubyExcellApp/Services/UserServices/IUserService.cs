using TonubyExcellApp.Models.DTOs.User;

namespace TonubyExcellApp.Services.UserServices
{
	public interface IUserService
	{
		Task<UserDto> Add(string Id, UserDto user);
		Task<UserDto> Edit(string Id, UserDto user);
		Task<UserDto> Get();

		Task<bool> Delete(string debtorName);
	}
}
