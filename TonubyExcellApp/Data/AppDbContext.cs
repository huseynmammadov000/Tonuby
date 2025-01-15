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
		public DbSet<PersonalCompanyCategory> PersonalCompanyCategories { get; set; }
		public DbSet<MoneyStorage> MoneyStorages { get; set; }
		public DbSet<MoneyTransferData> MoneyTransferDatas { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// PersonalCompanyCategory -> Company: One-to-Many
			modelBuilder.Entity<PersonalCompanyCategory>()
				.HasOne(pcc => pcc.Company)
				.WithMany(c => c.PersonalCompanyCategories)
				.HasForeignKey(pcc => pcc.CompanyId)
				.OnDelete(DeleteBehavior.Cascade); 

			// CategoryMonthlySales -> Category: One-to-Many
			modelBuilder.Entity<CategoryMonthlySales>()
				.HasOne(cms => cms.Category)
				.WithMany(c => c.MonthlySales)
				.HasForeignKey(cms => cms.CategoryId)
				.OnDelete(DeleteBehavior.Restrict);

			// User -> Debts: One-to-Many
			modelBuilder.Entity<User>()
				.HasMany(u => u.MoneyStorages)
				.WithOne(d => d.User)
				.HasForeignKey(d => d.UserId)
				.OnDelete(DeleteBehavior.Cascade); 

			// Checkout -> Product: One-to-Many
			modelBuilder.Entity<Checkout>()
				.HasOne(c => c.Product)
				.WithMany(p => p.Checkouts)
				.HasForeignKey(c => c.ProductId)
				.OnDelete(DeleteBehavior.Restrict); 

			// Checkout -> Customer: One-to-Many
			modelBuilder.Entity<Checkout>()
				.HasOne(c => c.Customer)
				.WithMany(cu => cu.Checkouts)
				.HasForeignKey(c => c.CustomerId)
				.OnDelete(DeleteBehavior.Restrict); 

			// CategoryCompany -> DailySales: One-to-Many
			modelBuilder.Entity<PersonalCompanyCategory>()
				.HasMany(cc => cc.DailySales)
				.WithOne(ds => ds.PersonalCompanyCategory)
				.HasForeignKey(ds => ds.PersonalCompanyCategoryId)
				.OnDelete(DeleteBehavior.Cascade); 

		

			// Company -> Checkout: One-to-Many
			modelBuilder.Entity<Checkout>()
				.HasOne(c => c.Company)
				.WithMany(c => c.Checkouts)
				.HasForeignKey(c => c.CompanyId)
				.OnDelete(DeleteBehavior.Restrict);

			// PersonalCompanyCategory -> Checkout: One-to-Many
			//modelBuilder.Entity<Checkout>()
		 //  .HasOne(c => c.PersonalCompanyCategory)
		 //  .WithMany(pcc => pcc.Checkouts)
		 //  .HasForeignKey(c => c.PersonalCompanyCategoryId)
		 //  .OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Product>()
	   .HasOne(p => p.PersonalCompanyCategory)
	   .WithMany(c => c.Products)
	   .HasForeignKey(p => p.PersonalCompanyCategoryId)
	   .OnDelete(DeleteBehavior.Cascade); // Cascade delete

			base.OnModelCreating(modelBuilder);
		}
	}
}
