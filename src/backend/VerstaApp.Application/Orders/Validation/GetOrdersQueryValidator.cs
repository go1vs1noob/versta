using FluentValidation;
using VerstaApp.Application.Common;
using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Application.Orders.Validation;

public sealed class GetOrdersQueryValidator : AbstractValidator<GetOrdersQuery>
{
    public GetOrdersQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Номер страницы должен быть не меньше 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PaginationConstants.MaxPageSize)
            .WithMessage($"Размер страницы должен быть от 1 до {PaginationConstants.MaxPageSize}.");

        RuleFor(x => x.Number)
            .MaximumLength(PaginationConstants.FilterMaxLength)
            .WithMessage($"Фильтр по номеру не может быть длиннее {PaginationConstants.FilterMaxLength} символов.")
            .When(x => x.Number is not null);

        RuleFor(x => x.SenderCity)
            .MaximumLength(PaginationConstants.FilterMaxLength)
            .WithMessage($"Фильтр по городу отправителя не может быть длиннее {PaginationConstants.FilterMaxLength} символов.")
            .When(x => x.SenderCity is not null);

        RuleFor(x => x.ReceiverCity)
            .MaximumLength(PaginationConstants.FilterMaxLength)
            .WithMessage($"Фильтр по городу получателя не может быть длиннее {PaginationConstants.FilterMaxLength} символов.")
            .When(x => x.ReceiverCity is not null);

        RuleFor(x => x.WeightFrom!.Value)
            .PrecisionScale(OrderConstants.WeightPrecision, OrderConstants.WeightScale, false)
            .WithMessage($"Минимальный вес может иметь не более {OrderConstants.WeightScale} знаков после запятой.")
            .OverridePropertyName(nameof(GetOrdersQuery.WeightFrom))
            .When(x => x.WeightFrom is not null);

        RuleFor(x => x.WeightTo!.Value)
            .PrecisionScale(OrderConstants.WeightPrecision, OrderConstants.WeightScale, false)
            .WithMessage($"Максимальный вес может иметь не более {OrderConstants.WeightScale} знаков после запятой.")
            .OverridePropertyName(nameof(GetOrdersQuery.WeightTo))
            .When(x => x.WeightTo is not null);

        RuleFor(x => x)
            .Must(x => x.WeightFrom <= x.WeightTo)
            .WithMessage("Минимальный вес не может быть больше максимального.")
            .When(x => x.WeightFrom is not null && x.WeightTo is not null);

        RuleFor(x => x)
            .Must(x => x.PickupDateFrom <= x.PickupDateTo)
            .WithMessage("Дата начала диапазона не может быть позже даты окончания.")
            .When(x => x.PickupDateFrom is not null && x.PickupDateTo is not null);
    }
}
