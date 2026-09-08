using OrderFlow.Domain.Enums;

namespace OrderFlow.Domain.ReadModels
{
    public class OrderDashboardReadModel
    {
        public Guid OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
    }
}
