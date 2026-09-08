using MediatR;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Models;
using OrderFlow.Domain.Shared;
using OrderFlow.Domain.Enums;
namespace OrderFlow.Application.Features.Orders.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ResultT<Guid>>
    {
        private readonly IApplicationDbContext _dbContext;

        public CreateOrderCommandHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultT<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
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
            return ResultT<Guid>.Success(order.Id);
        }
    }
}
