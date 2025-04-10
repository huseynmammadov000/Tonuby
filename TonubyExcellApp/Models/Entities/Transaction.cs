namespace TonubyExcellApp.Models.Entities;

public class Transaction:BaseEntity
{
	public Customer Customer { get; set; }
	public string CustomerId { get; set; }
	public string? CustomerCompanyName { get; set; }

	public Product? Product { get; set; }
	public string? ProductId { get; set; }

	public Company? Company { get; set; }
	public string? CompanyId { get; set; }

	public string? PersonalCompanyCategoryId { get; set; }
	public PersonalCompanyCategory PersonalCompanyCategory { get; set; }

	public double? Receivable { get; set; } = 0;
	public double? Payable { get; set; } = 0;

	public bool isPaid { get; set; } = false;
	public DateTime? DateTime { get; set; }
	public string? Note { get; set; }  //qeyd
}
