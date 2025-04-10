namespace TonubyExcellApp.Models.DTOs.Transaction;

public class CheckTransactionResponse
{
	public bool isExists { get; set; } = false;

	public double? Payable { get; set; } = 0;
	public double? Receivable { get; set; } = 0;
}
