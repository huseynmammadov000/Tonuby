using System.Text.Json.Serialization;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Models.DTOs.User
{
	public class UserDto
	{
		public string FullName { get; set; } = null!;

		public double? Bank { get; set; } 
		public double? Card { get; set; }
		public List<DebtDto>? Debts { get; set; }= new List<DebtDto>();
	}
}
