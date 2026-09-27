using System.Diagnostics;
using System.Diagnostics.Metrics;
namespace OrderFlow.Application.Common
{
    public static class DiagnosticsConfig
    {
        public static readonly ActivitySource ActivitySource = new("OrderFlow.Tracer");
        public static readonly Meter Meter = new("OrderFlow.Meter");

        public static readonly Counter<int> OrdersCreatedCounter = Meter.CreateCounter<int>("orders.created.count", description: "Number of orders created");

        public static readonly UpDownCounter<int> PendingOrdersCounter = Meter.CreateUpDownCounter<int>("orders.pending.count", description: "Current number of pending orders");

        public static readonly Counter<int> WorkerActivityCounter = Meter.CreateCounter<int>("worker.activity.count", description: "Worker execution count");
    }
}
