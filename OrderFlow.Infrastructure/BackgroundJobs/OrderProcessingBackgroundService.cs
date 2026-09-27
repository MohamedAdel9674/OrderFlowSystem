
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderFlow.Application.Abstractions.Caching;
using OrderFlow.Application.Common;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.ReadModels;

namespace OrderFlow.Infrastructure.BackgroundJobs
{
    public class OrderProcessingBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        private readonly ILogger<OrderProcessingBackgroundService> _logger;
        public OrderProcessingBackgroundService(IServiceProvider serviceProvider 
            , ILogger<OrderProcessingBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Order Background Service is starting.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Background Worker started processing pending orders.");
                    using var scope = _serviceProvider.CreateScope();

                    var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
                    var cacheService = scope.ServiceProvider.GetRequiredService<ICacheService>();
                    var pendingOrders = await dbContext.Orders
                        .Where(o => o.Status == OrderStatus.Pending)
                        .ToListAsync(stoppingToken);

                    if (pendingOrders.Any())
                    {
                        foreach (var order in pendingOrders)
                        {
                            order.Status = OrderStatus.Completed;
                            string cacheKey = $"Order_{order.Id}";
                            await cacheService.RemoveAsync(cacheKey);
                        }

                        await dbContext.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation("Processed {Count} orders to Completed.", pendingOrders.Count);
                        DiagnosticsConfig.PendingOrdersCounter.Add(-pendingOrders.Count);
                    }

                    await dbContext.OrderDashboardReadModels.ExecuteDeleteAsync(stoppingToken);

                    var summaryData = await dbContext.Orders
                        .Include(o => o.OrderItems)
                        .Select(o => new OrderDashboardReadModel
                        {
                            OrderId = o.Id,
                            CustomerName = o.Customer.Name, 
                            ItemCount = o.OrderItems.Sum(i => i.Quantity),
                            Total = o.OrderTotal,
                            Status = o.Status
                        }).ToListAsync(stoppingToken);

                    if (summaryData.Any())
                    {
                        await dbContext.OrderDashboardReadModels.AddRangeAsync(summaryData, stoppingToken);
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                    _logger.LogInformation("Background Worker successfully processed {Count} pending orders.", pendingOrders.Count);
                    _logger.LogInformation("Materialized View refreshed successfully.");
                    DiagnosticsConfig.WorkerActivityCounter.Add(1);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while executing background tasks.");
                }
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
