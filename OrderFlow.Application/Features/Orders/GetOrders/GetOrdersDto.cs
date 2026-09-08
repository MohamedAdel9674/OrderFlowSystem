
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Features.Orders.GetOrders
{
    public class GetOrdersDto
    {
        public Guid Id { get; set; }
        public DateTime OrderAt { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
    }
}
