using FluentValidation;

namespace Application.Parcels.Commands;

public class DeleteParcelCommandValidator : AbstractValidator<DeleteParcelCommand>
{
    public DeleteParcelCommandValidator()
    {
        RuleFor(x => x.ParcelId).NotEmpty();
    }
}
