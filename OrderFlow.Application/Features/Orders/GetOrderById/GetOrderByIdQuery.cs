
using MediatR;
using OrderFlow.Domain.Shared;

namespace OrderFlow.Application.Features.Orders.GetOrderById;
    public record GetOrderByIdQuery(Guid OrderId) : IRequest<ResultT<OrderResponseDto>>;
