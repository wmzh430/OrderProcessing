using Microsoft.EntityFrameworkCore;
using OrderProcessingService.Domain.Entities;
using OrderProcessingService.Domain.ValueObjects;

namespace OrderProcessingService.Infrastructure.Data
{
    public class OrderDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }

        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Order entity and Value Objects
            modelBuilder.Entity<Order>().HasKey(o => o.OrderNumber);
            modelBuilder.Entity<Order>().OwnsMany(o => o.Products, p =>
            {
                p.Property(x => x.ProductId).IsRequired();
                p.Property(x => x.ProductName).IsRequired();
                p.Property(x => x.ProductAmount).IsRequired();
                p.Property(x => x.ProductPrice).IsRequired();
            });
            modelBuilder.Entity<Order>().OwnsOne(o => o.InvoiceAddress, a => a.Property(x => x.Value).IsRequired());
            modelBuilder.Entity<Order>().OwnsOne(o => o.InvoiceEmailAddress, e => e.Property(x => x.Value).IsRequired());
            modelBuilder.Entity<Order>().OwnsOne(o => o.InvoiceCreditCardNumber, c => c.Property(x => x.Value).IsRequired());
        }
    }
} 