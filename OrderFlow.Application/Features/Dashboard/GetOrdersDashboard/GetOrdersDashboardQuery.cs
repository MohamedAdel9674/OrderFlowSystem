using MediatR;
using OrderFlow.Domain.ReadModels;
using OrderFlow.Domain.Shared;
namespace OrderFlow.Application.Features.Dashboard.GetOrdersDashboard
{
    public record GetOrdersDashboardQuery() : IRequest<ResultT<List<OrderDashboardReadModel>>>;
}
