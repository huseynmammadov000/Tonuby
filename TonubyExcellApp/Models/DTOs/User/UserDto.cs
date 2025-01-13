using System.Text.Json.Serialization;
using TonubyExcellApp.Models.DTOs.MoneyStorage;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Models.DTOs.User
{
	public class UserDto
	{
		public string FullName { get; set; } = null!;


		public List<MoneyStorageDto> MoneyStorages { get; set; } = new List<MoneyStorageDto>();
	}
}
