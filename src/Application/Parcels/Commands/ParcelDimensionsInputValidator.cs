using FluentValidation;

namespace Application.Parcels.Commands;

public class ParcelDimensionsInputValidator : AbstractValidator<ParcelDimensionsInput>
{
    public ParcelDimensionsInputValidator()
    {
        RuleFor(x => x.LengthCm).GreaterThan(0).When(x => x.LengthCm.HasValue);
        RuleFor(x => x.WidthCm).GreaterThan(0).When(x => x.WidthCm.HasValue);
        RuleFor(x => x.HeightCm).GreaterThan(0).When(x => x.HeightCm.HasValue);
        RuleFor(x => x.DeclaredValue).GreaterThanOrEqualTo(0).When(x => x.DeclaredValue.HasValue);
    }
}
