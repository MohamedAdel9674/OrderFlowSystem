using Microsoft.EntityFrameworkCore;
using OrderFlow.Domain.Models;
using OrderFlow.Domain.ReadModels;

namespace OrderFlow.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Order> Orders { get; }
        DbSet<Product> Products { get; }
        DbSet<OrderItem> OrderItems { get; }
        DbSet<Customer> Customers { get; }
        DbSet<OrderDashboardReadModel> OrderDashboardReadModels { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
