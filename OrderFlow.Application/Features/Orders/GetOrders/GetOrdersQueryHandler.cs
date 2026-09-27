using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Shared;

namespace OrderFlow.Application.Features.Orders.GetOrders
{
    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, ResultT<List<GetOrdersDto>>>
    {
        private readonly IApplicationDbContext _Context;

        public GetOrdersQueryHandler(IApplicationDbContext context)
        {
            _Context = context;
        }

        public async Task<ResultT<List<GetOrdersDto>>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            using var activity = DiagnosticsConfig.ActivitySource.StartActivity("GetOrders");
            var query = _Context.Orders.AsQueryable();
            if(request.CustomerId.HasValue)
            {
                query = query.Where(c => c.CustomerId == request.CustomerId);
            }
            var result = await query.Select(s => new GetOrdersDto
            {
                Id = s.Id,
                Status = s.Status,
                OrderAt = s.OrderAt,
                TotalAmount = s.OrderTotal
            }).OrderByDescending(o => o.OrderAt).ToListAsync(cancellationToken);
            return ResultT<List<GetOrdersDto>>.Success(result);
        }
    }
}
