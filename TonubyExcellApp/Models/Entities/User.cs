using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.Entities;

public class User : BaseEntity
{
	public string FullName { get; set; } = null!;
	public string Email { get; set; } = null!;
	public string PasswordHash { get; set; } = null!;
	public string? RefreshToken { get; set; }
	public DateTime? RefreshTokenExpiry { get; set; }
	public Role Role { get; set; }

	virtual public ICollection<Product>? Products { get; set; }
	virtual public ICollection<Customer>? Customers { get; set; }
	virtual public ICollection<Checkout>? Checkouts { get; set; }
	virtual public List<Notification>? Notifications { get; set; }
	public ICollection<Subscription> Subscriptions { get; set; } = [];

	public double? Bank { get; set; }
	public double? Card { get; set; }
	virtual public List<Debt>? Debts { get; set; } = new List<Debt>();

}
