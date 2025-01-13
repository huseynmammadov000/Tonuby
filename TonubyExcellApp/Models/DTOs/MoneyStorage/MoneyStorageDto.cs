namespace TonubyExcellApp.Models.DTOs.MoneyStorage
{
	public class MoneyStorageDto
	{
		public string StorageName { get; set; }

		public double Amount { get; set; }

		public string? UserId { get; set; }
		public string CompanyId { get; set; }
	}
}
