
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.ReadModels;

namespace OrderFlow.Infrastructure.Configurations
{
    public class OrderDashboardReadModelConfiguration : IEntityTypeConfiguration<OrderDashboardReadModel>
    {
        public void Configure(EntityTypeBuilder<OrderDashboardReadModel> builder)
        {
            builder.ToTable("OrderDashboard_ReadModel");

            builder.HasKey(x => x.OrderId);
            builder.Property(x => x.CustomerName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Total)
                   .HasColumnType("decimal(18,2)");
        }
    }
}
