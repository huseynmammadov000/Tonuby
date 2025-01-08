using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}

		public DbSet<User> Users { get; set; }
		public DbSet<Checkout> Checkouts { get; set; }
		public DbSet<Category> Categories { get; set; }
		public DbSet<Customer> Customers { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<Referance> Referances { get; set; }
		public DbSet<CategoryMonthlySales> CategoryMonthlySales { get; set; }
		public DbSet<CategoryCompanyMonthSales> CategoryCompanyMonthSales { get; set; }
		public DbSet<Company> Companies { get; set; }
		public DbSet<CategoryCompany> CategoryCompanies { get; set; }
		public DbSet<DailySales> DailySales { get; set; }
		public DbSet<Debt> Debts { get; set; }
		public DbSet<Meeting> Meetings { get; set; }
		public DbSet<Notification> Notifications { get; set; }
		public DbSet<Subscription> Subscriptions { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Product - Category: One-to-Many
			modelBuilder.Entity<Product>()
				.HasOne(p => p.Category)
				.WithMany(c => c.Products)
				.HasForeignKey(p => p.CategoryId)
				.OnDelete(DeleteBehavior.SetNull);

			// CategoryMonthlySales - Category: One-to-Many
			modelBuilder.Entity<CategoryMonthlySales>()
				.HasOne(cms => cms.Category)
				.WithMany(c => c.MonthlySales)
				.HasForeignKey(cms => cms.CategoryId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<User>()
			.HasMany(u => u.Debts)
			.WithOne(d => d.User)
			.HasForeignKey(d => d.UserId)
			.OnDelete(DeleteBehavior.Cascade);
			// Product - Checkout: One-to-Many
			modelBuilder.Entity<Checkout>()
				.HasOne(c => c.Product)
				.WithMany(p => p.Checkouts)
				.HasForeignKey(c => c.ProductId)
				.OnDelete(DeleteBehavior.Cascade);

			// Customer - Checkout: One-to-Many
			modelBuilder.Entity<Checkout>()
				.HasOne(c => c.Customer)
				.WithMany(cu => cu.Checkouts)
				.HasForeignKey(c => c.CustomerId)
				.OnDelete(DeleteBehavior.Cascade);

			// Customer - Company: One-to-Many
			modelBuilder.Entity<Customer>()
				.HasOne(c => c.Company)
				.WithMany(co => co.Customers)
				.HasForeignKey(c => c.CompanyId)
				.OnDelete(DeleteBehavior.Restrict);

			// Company - CategoryCompany: One-to-Many
			modelBuilder.Entity<CategoryCompany>()
				.HasOne(cc => cc.Company)
				.WithMany(co => co.CategoryCompanies)
				.HasForeignKey(cc => cc.CompanyId)
				.OnDelete(DeleteBehavior.Cascade);

			// CategoryCompany - DailySales: One-to-Many
			modelBuilder.Entity<CategoryCompany>()
				.HasMany(cc => cc.DailySales)
				.WithOne(ds => ds.CategoryCompany)
				.HasForeignKey(ds => ds.CategoryCompanyId)
				.OnDelete(DeleteBehavior.Cascade);

			// Unique Constraint for DailySales
			modelBuilder.Entity<DailySales>()
				.HasIndex(ds => new { ds.CategoryCompanyId, ds.Year, ds.Month, ds.Day })
				.IsUnique();

			// Optional: Customize any other configurations
			base.OnModelCreating(modelBuilder);
		}
	}
}
