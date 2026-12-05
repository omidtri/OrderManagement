using FluentValidation;
using OrderManagement.Application.Contracts.Requests.Orders;

namespace OrderManagement.Application.Common.Validators;

public sealed class CreateOrderRequestValidator
    : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required.");

        RuleFor(x => x.Items)
            .NotNull()
            .WithMessage("Order items are required.")
            .Must(items => items != null && items.Count > 0)
            .WithMessage("An order must contain at least one item.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateOrderItemRequestValidator());
    }
}