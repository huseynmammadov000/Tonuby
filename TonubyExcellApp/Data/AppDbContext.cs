using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
	}

}
