
namespace OrderFlow.Application.Features.Orders.CreateOrder;
    public class OrderItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public Decimal UnitPrice { get; set; }
    }

