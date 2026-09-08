using FluentValidation;
namespace OrderFlow.Application.Features.Orders.CreateOrder
{
    public class OrderItemValidator : AbstractValidator<OrderItemDto>
    {
        public OrderItemValidator()
        {
            RuleFor(x => x.ProductId).NotEmpty().WithMessage("Product ID is required.");
            RuleFor(x => x.ProductName).NotEmpty().MaximumLength(100)
                .WithMessage("Product Name is Required and the maximum length is 100.");
            RuleFor(x => x.Quantity).NotEmpty().GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
            RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Price must be greater than 0.");
        }
    }
}
