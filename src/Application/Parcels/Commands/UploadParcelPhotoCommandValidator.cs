using FluentValidation;

namespace Application.Parcels.Commands;

public class UploadParcelPhotoCommandValidator : AbstractValidator<UploadParcelPhotoCommand>
{
    public UploadParcelPhotoCommandValidator()
    {
        RuleFor(x => x.ParcelId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Length).GreaterThan(0);
    }
}
