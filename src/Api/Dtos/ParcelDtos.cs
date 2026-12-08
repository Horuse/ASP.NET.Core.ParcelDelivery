using Application.Common.Models;
using Application.Parcels.Commands;
using Domain.Parcels;

namespace Api.Dtos;

public record ParcelDimensionsDto(decimal? LengthCm, decimal? WidthCm, decimal? HeightCm, decimal? DeclaredValue)
{
    public static ParcelDimensionsDto FromDomainModel(ParcelDimensions dimensions)
        => new(dimensions.LengthCm, dimensions.WidthCm, dimensions.HeightCm, dimensions.DeclaredValue);

    public ParcelDimensionsInput ToInput() => new(LengthCm, WidthCm, HeightCm, DeclaredValue);
}

public record RouteStopDto(Guid BranchId, string BranchName, string City, int StopOrder)
{
    public static RouteStopDto FromDomainModel(ParcelBranch stop)
        => new(stop.BranchId.Value, stop.Branch?.Name ?? string.Empty, stop.Branch?.City ?? string.Empty,
            stop.StopOrder);

    public static IReadOnlyList<RouteStopDto> FromRoute(IEnumerable<ParcelBranch> route)
        => route.OrderBy(x => x.StopOrder).Select(FromDomainModel).ToList();
}

public record ParcelDto(
    Guid Id,
    string TrackingNumber,
    string Description,
    string RecipientName,
    decimal Weight,
    ParcelStatus Status,
    DateTime? ShippedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    ParcelDimensionsDto Dimensions,
    IReadOnlyList<RouteStopDto> Route,
    IReadOnlyList<ParcelPhotoDto> Photos)
{
    public static ParcelDto FromDomainModel(Parcel parcel, string photosRequestPath)
        => new(parcel.Id.Value, parcel.TrackingNumber, parcel.Description, parcel.RecipientName, parcel.Weight,
            parcel.Status, parcel.ShippedAt, parcel.CreatedAt, parcel.UpdatedAt,
            ParcelDimensionsDto.FromDomainModel(parcel.Dimensions), RouteStopDto.FromRoute(parcel.Route),
            parcel.Photos.OrderBy(x => x.CreatedAt)
                .Select(x => ParcelPhotoDto.FromDomainModel(x, photosRequestPath)).ToList());
}

public record ParcelTrackingDto(
    string TrackingNumber,
    ParcelStatus Status,
    DateTime? ShippedAt,
    IReadOnlyList<RouteStopDto> Route)
{
    public static ParcelTrackingDto FromDomainModel(Parcel parcel)
        => new(parcel.TrackingNumber, parcel.Status, parcel.ShippedAt, RouteStopDto.FromRoute(parcel.Route));
}

public record CreateParcelDto(
    string TrackingNumber,
    string Description,
    string RecipientName,
    decimal Weight,
    IReadOnlyList<Guid> BranchIds,
    ParcelDimensionsDto? Dimensions);

public record UpdateParcelDto(
    Guid Id,
    string TrackingNumber,
    string Description,
    string RecipientName,
    decimal Weight,
    ParcelStatus Status,
    DateTime? ShippedAt,
    IReadOnlyList<Guid> BranchIds,
    ParcelDimensionsDto? Dimensions);

public record ParcelsFilterDto(ParcelStatus? Status, Guid? BranchId, int Page = 1, int PageSize = 20)
{
    public ParcelsFilter ToDomainModel()
        => new(Status, BranchId is null ? null : new Domain.Branches.BranchId(BranchId.Value), Page, PageSize);
}

public record PagedResultDto<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public static PagedResultDto<T> FromDomainModel<TSource>(PagedResult<TSource> result, Func<TSource, T> map)
        => new(result.Items.Select(map).ToList(), result.Page, result.PageSize, result.TotalCount);
}
