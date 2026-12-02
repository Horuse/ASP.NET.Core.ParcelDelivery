using Domain.Branches;
using Domain.Parcels;

namespace Application.Common.Models;

public record ParcelsFilter(ParcelStatus? Status, BranchId? BranchId, int Page, int PageSize);
