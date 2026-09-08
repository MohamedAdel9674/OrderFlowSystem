using OrderFlow.Domain.Models;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.ReadModels;

namespace OrderFlow.Infrastructure.Data
{
    public class OrderFlowDbContext : DbContext, IApplicationDbContext
    {
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OrderDashboardReadModel> OrderDashboardReadModels => Set<OrderDashboardReadModel>();
        public OrderFlowDbContext(DbContextOptions<OrderFlowDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entity mappings here
            modelBuilder.ApplyConfigurationsFromAssembly(
                        typeof(OrderFlowDbContext).Assembly);
        }
    }
}
