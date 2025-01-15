namespace TonubyExcellApp.Models.Entities
{
	public class MoneyTransferData:BaseEntity
	{
		public string SenderCompany {  get; set; }
		public string? SenderCompanyId { get; set; }

		public string ReceiverCompany { get; set; }
		public string? ReceiverCompanyId { get; set; }


		public double Amount { get; set; }
		public DateTime DateTime { get; set; } = DateTime.UtcNow;
	}
}
