namespace TonubyExcellApp.Models.Entities;

public class User : BaseEntity
{
	public string FullName { get; set; } = null!;
	public string Email { get; set; } = null!;
	public string PasswordHash { get; set; } = null!;
	public string? RefreshToken { get; set; }
	public DateTime? RefreshTokenExpiry { get; set; }

	public ICollection<Product>? Products { get; set; } 
	public ICollection<Customer>? Customers { get; set; } 
	public ICollection<Checkout>? Checkouts { get; set; }
}
