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

        RuleFor(x => x.Items)
            .Must(items =>
                items == null ||
                items.GroupBy(x => x.ProductId)
                    .All(group =>
                        group.Sum(x => (long)x.Quantity) <= int.MaxValue))
            .WithMessage("Total quantity of a product is too large.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateOrderItemRequestValidator());
    }
}