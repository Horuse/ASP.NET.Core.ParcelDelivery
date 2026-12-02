using Domain.Branches;

namespace Application.Branches.Exceptions;

public abstract class BranchException(BranchId branchId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public BranchId BranchId { get; } = branchId;
}

public class BranchAlreadyExistsException(BranchId branchId)
    : BranchException(branchId, $"Branch already exists under id {branchId}");

public class BranchNotFoundException(BranchId branchId)
    : BranchException(branchId, $"Branch not found under id {branchId}");

public class BranchUnhandledException(BranchId branchId, Exception? innerException = null)
    : BranchException(branchId, $"Unhandled exception under id {branchId}", innerException);
