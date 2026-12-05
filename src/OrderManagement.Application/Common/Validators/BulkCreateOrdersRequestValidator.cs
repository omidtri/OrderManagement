using FluentValidation;
using OrderManagement.Application.Contracts.Requests.Orders;

namespace OrderManagement.Application.Common.Validators;

public sealed class BulkCreateOrdersRequestValidator
    : AbstractValidator<BulkCreateOrdersRequest>
{
    public BulkCreateOrdersRequestValidator()
    {
        RuleFor(x => x.Orders)
            .NotNull()
            .WithMessage("Orders are required.")
            .Must(orders => orders != null && orders.Count > 0)
            .WithMessage("At least one order is required.")
            .Must(orders => orders != null && orders.Count <= 100)
            .WithMessage("A maximum of 100 orders can be submitted at once.");

        RuleForEach(x => x.Orders)
            .SetValidator(new CreateOrderRequestValidator());
    }
}