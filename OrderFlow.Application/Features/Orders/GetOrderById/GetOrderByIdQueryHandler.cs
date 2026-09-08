using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Abstractions.Caching;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Shared;

namespace OrderFlow.Application.Features.Orders.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, ResultT<OrderResponseDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICacheService _cache; 

    public GetOrderByIdQueryHandler(IApplicationDbContext dbContext, ICacheService cache)
    {
        _dbContext = dbContext;
        _cache = cache;
    }

    public async Task<ResultT<OrderResponseDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = $"Order_{request.OrderId}";
        var cachedOrderString = await _cache.GetAsync<OrderResponseDto>(cacheKey);

        if (cachedOrderString != null)
        {
            return ResultT<OrderResponseDto>.Success(cachedOrderString);
        }
        var order = await _dbContext.Orders
            .Include(s => s.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
            return ResultT<OrderResponseDto>.Failure("This Order is not found", ErrorType.NotFound);

        var orderItemsDto = order.OrderItems.Select(item => new OrderItemResponseDto
        {
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            TotalPrice = item.TotalPrice
        }).ToList();

        var orderDto = new OrderResponseDto
        {
            Id = order.Id,
            Status = order.Status,
            OrderAt = order.OrderAt,
            OrderTotal = order.OrderTotal,
            OrderItems = orderItemsDto
        };
        await _cache.SetAsync<OrderResponseDto>(cacheKey, orderDto, TimeSpan.FromMinutes(10));
        return ResultT<OrderResponseDto>.Success(orderDto);
    }
}