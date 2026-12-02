using FluentValidation;

namespace Application.Parcels.Commands;

public class UpdateParcelCommandValidator : AbstractValidator<UpdateParcelCommand>
{
    public UpdateParcelCommandValidator()
    {
        RuleFor(x => x.ParcelId).NotEmpty();
        RuleFor(x => x.TrackingNumber).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Weight).InclusiveBetween(0.01m, 1000m);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.ShippedAt).LessThanOrEqualTo(_ => DateTime.UtcNow).When(x => x.ShippedAt.HasValue);
        RuleFor(x => x.BranchIds).NotEmpty()
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Branch ids must be unique.");
        RuleForEach(x => x.BranchIds).NotEmpty();
        RuleFor(x => x.Dimensions!).SetValidator(new ParcelDimensionsInputValidator()).When(x => x.Dimensions is not null);
    }
}
