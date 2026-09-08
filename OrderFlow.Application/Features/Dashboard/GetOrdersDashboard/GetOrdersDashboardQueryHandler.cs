
using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.ReadModels;
using OrderFlow.Domain.Shared;

namespace OrderFlow.Application.Features.Dashboard.GetOrdersDashboard
{
    public class GetOrdersDashboardQueryHandler : IRequestHandler<GetOrdersDashboardQuery, ResultT<List<OrderDashboardReadModel>>>
    {
        private readonly IApplicationDbContext _dbContext;

        public GetOrdersDashboardQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultT<List<OrderDashboardReadModel>>> Handle(GetOrdersDashboardQuery request, CancellationToken cancellationToken)
        {
            var dashboardOrders = await _dbContext.OrderDashboardReadModels
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            return ResultT<List<OrderDashboardReadModel>>.Success(dashboardOrders);
        }
    }
}
