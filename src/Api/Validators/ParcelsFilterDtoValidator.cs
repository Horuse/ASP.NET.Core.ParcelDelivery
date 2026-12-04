using Api.Dtos;
using FluentValidation;

namespace Api.Validators;

public class ParcelsFilterDtoValidator : AbstractValidator<ParcelsFilterDto>
{
    public ParcelsFilterDtoValidator()
    {
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
        RuleFor(x => x.BranchId).NotEqual(Guid.Empty).When(x => x.BranchId.HasValue);
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
