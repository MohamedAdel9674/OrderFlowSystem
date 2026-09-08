using MediatR;
using OrderFlow.Domain.Shared;

namespace OrderFlow.Application.Features.Orders.CreateOrder;
    public record CreateOrderCommand(Guid CustomerId , List<OrderItemDto> Items):IRequest<ResultT<Guid>>;
