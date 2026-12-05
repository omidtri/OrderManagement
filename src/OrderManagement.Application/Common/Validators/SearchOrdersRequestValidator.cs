using FluentValidation;
using OrderManagement.Application.Contracts.Requests.Orders;

namespace OrderManagement.Application.Common.Validators;

public sealed class SearchOrdersRequestValidator
    : AbstractValidator<SearchOrdersRequest>
{
    public SearchOrdersRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("PageNumber must be greater than zero.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.FromDate)
            .LessThanOrEqualTo(x => x.ToDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage("FromDate cannot be greater than ToDate.");
    }
}