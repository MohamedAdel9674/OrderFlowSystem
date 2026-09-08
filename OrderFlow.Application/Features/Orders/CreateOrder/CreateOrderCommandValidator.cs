using FluentValidation;
namespace OrderFlow.Application.Features.Orders.CreateOrder
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty()
                .WithMessage("Customer Id Is Requerd.");
            RuleFor(x => x.Items).NotEmpty()
                .WithMessage("The Order Must Contain At Least One Item.");
            RuleForEach(x => x.Items).SetValidator(new OrderItemValidator());
        }
    }
}
