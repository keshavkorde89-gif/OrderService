using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using Polly;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OrderService.Infrastructure.Repositories
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
		public DbSet<Order> Orders { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<Order>().OwnsMany(o => o.Items);
		}
	}
}
