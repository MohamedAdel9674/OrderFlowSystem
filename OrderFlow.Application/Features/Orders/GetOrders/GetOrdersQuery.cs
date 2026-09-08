
using MediatR;
using OrderFlow.Domain.Shared;

namespace OrderFlow.Application.Features.Orders.GetOrders
{
    public record GetOrdersQuery(Guid? CustomerId) : IRequest<ResultT<List<GetOrdersDto>>>;
}
