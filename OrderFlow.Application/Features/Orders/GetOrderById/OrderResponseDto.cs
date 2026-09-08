
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Models;

namespace OrderFlow.Application.Features.Orders.GetOrderById;
    public class OrderResponseDto
    {
        public Guid Id { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderAt { get; set; }
        public decimal OrderTotal { get; set; }
        public ICollection<OrderItemResponseDto> OrderItems { get; set; } = new List<OrderItemResponseDto>();
}
