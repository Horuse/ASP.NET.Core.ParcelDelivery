using FluentValidation;

namespace Application.Branches.Commands;

public class DeleteBranchCommandValidator : AbstractValidator<DeleteBranchCommand>
{
    public DeleteBranchCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
    }
}
