using FluentValidation;

namespace Application.Parcels.Commands;

public class CreateParcelCommandValidator : AbstractValidator<CreateParcelCommand>
{
    public CreateParcelCommandValidator()
    {
        RuleFor(x => x.TrackingNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Weight).InclusiveBetween(0.01m, 1000m);
    }
}