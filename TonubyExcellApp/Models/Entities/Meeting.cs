using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.Entities;

public class Meeting : BaseEntity
{
	public string Name { get; set; } = null!;
	public string? Result { get; set; }
	public string CompanyName { get; set; } = null!;
	public string? Description { get; set; }
	public Status Status { get; set; } = Status.Pending;
	public DateTime Date { get; set; }
	public string? CustomerId { get; set; }
	public Customer? Customer { get; set; }
	public string ManagerId { get; set; } = null!;
	public User Manager { get; set; } = null!;
}