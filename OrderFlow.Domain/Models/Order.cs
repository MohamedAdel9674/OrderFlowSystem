using OrderFlow.Domain.Enums;

namespace OrderFlow.Domain.Models
{
    public class Order
    {
        public Guid Id { get; set; } 
        public OrderStatus Status { get; set; }
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public DateTime OrderAt { get; set; } = DateTime.UtcNow;
        public decimal OrderTotal => OrderItems.Sum(item => item.TotalPrice);

    }
}
