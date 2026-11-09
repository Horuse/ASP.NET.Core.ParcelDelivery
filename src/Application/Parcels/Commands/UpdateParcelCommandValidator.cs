using FluentValidation;

namespace Application.Parcels.Commands;

public class UpdateParcelCommandValidator : AbstractValidator<UpdateParcelCommand>
{
    public UpdateParcelCommandValidator()
    {
        RuleFor(x => x.ParcelId).NotEmpty();
        RuleFor(x => x.TrackingNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Weight).InclusiveBetween(0.01m, 1000m);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.ShippedAt).LessThanOrEqualTo(_ => DateTime.UtcNow).When(x => x.ShippedAt.HasValue);
    }
}
