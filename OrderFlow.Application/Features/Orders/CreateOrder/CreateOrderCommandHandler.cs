using MediatR;
using Microsoft.Extensions.Logging;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Models;
using OrderFlow.Domain.Shared;
using OrderFlow.Application.Common;
namespace OrderFlow.Application.Features.Orders.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ResultT<Guid>>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly ILogger<CreateOrderCommandHandler> _logger;
        public CreateOrderCommandHandler(IApplicationDbContext dbContext , ILogger<CreateOrderCommandHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<ResultT<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            using var activity = DiagnosticsConfig.ActivitySource.StartActivity("CreateOrder");
            _logger.LogInformation("Starting Order creation process.");
            var ordersItems = request.Items.Select(x => new OrderItem
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Quantity = x.Quantity,  
                UnitPrice = x.UnitPrice
            }).ToList();
            var order = new Order
            {
                Status = OrderStatus.Pending,
                CustomerId = request.CustomerId,
                OrderItems = ordersItems
            };
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Order created successfully with ID: {OrderId}", order.Id);
            DiagnosticsConfig.OrdersCreatedCounter.Add(1);
            DiagnosticsConfig.PendingOrdersCounter.Add(1);
            return ResultT<Guid>.Success(order.Id);
        }
    }
}
