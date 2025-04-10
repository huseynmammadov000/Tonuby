namespace TonubyExcellApp.Models.DTOs.Transaction;

public class TransactionRequestDto
{
	public string? Id { get; set; }

	public string? CompanyId { get; set; }

	public string? PersonalCompanyCategoryId { get; set; }
	public string? PersonalCompanyCategoryName { get; set; }


	public string? CustomerId { get; set; }
	public string? CustomerCompanyName { get; set; }


	public string? ProductId { get; set; }
	public string? ProductName { get; set; }

	public double? Receivable { get; set; }
	public double? Payable { get; set; }

	public bool isPaid { get; set; } = false;
	public string? Note { get; set; }
	public DateTime? DateTime { get; set; }
	public DateTime? CreatedTime { get; set; }
}
