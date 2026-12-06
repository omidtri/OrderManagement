using FluentValidation;
using OrderManagement.Application.Contracts.Requests.Orders;

namespace OrderManagement.Application.Common.Validators;

public sealed class SearchOrdersRequestValidator
    : AbstractValidator<SearchOrdersRequest>
{
    public SearchOrdersRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);
    }
}