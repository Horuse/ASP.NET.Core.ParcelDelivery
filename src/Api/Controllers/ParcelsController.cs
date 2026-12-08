using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Parcels.Commands;
using Domain.Parcels;
using MediatR;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Controllers;

[Route("parcels")]
[ApiController]
public class ParcelsController(
    ISender sender,
    IParcelQueries parcelQueries,
    IParcelPhotoQueries parcelPhotoQueries,
    IOptions<FileStorageSettings> fileStorageSettings) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<ParcelDto>>> GetParcels(
        [FromQuery] ParcelsFilterDto filter,
        CancellationToken cancellationToken)
    {
        var parcels = await parcelQueries.GetPage(filter.ToDomainModel(), cancellationToken);
        return PagedResultDto<ParcelDto>.FromDomainModel(parcels, ParcelDto.FromDomainModel);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ParcelDto>> GetParcel(Guid id, CancellationToken cancellationToken)
    {
        var parcel = await parcelQueries.GetById(new ParcelId(id), cancellationToken);

        return parcel.Match<ActionResult<ParcelDto>>(
            p => ParcelDto.FromDomainModel(p),
            () => NotFound());
    }

    [HttpGet("track/{trackingNumber}")]
    public async Task<ActionResult<ParcelTrackingDto>> TrackParcel(
        string trackingNumber,
        CancellationToken cancellationToken)
    {
        var parcel = await parcelQueries.GetByTrackingNumber(trackingNumber, cancellationToken);

        return parcel.Match<ActionResult<ParcelTrackingDto>>(
            p => ParcelTrackingDto.FromDomainModel(p),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<ParcelDto>> CreateParcel(
        [FromBody] CreateParcelDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateParcelCommand
        {
            TrackingNumber = request.TrackingNumber,
            Description = request.Description,
            RecipientName = request.RecipientName,
            Weight = request.Weight,
            BranchIds = request.BranchIds,
            Dimensions = request.Dimensions?.ToInput()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ParcelDto>>(
            p => CreatedAtAction(nameof(GetParcel), new { id = p.Id.Value }, ParcelDto.FromDomainModel(p)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<ParcelDto>> UpdateParcel(
        [FromBody] UpdateParcelDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateParcelCommand
        {
            ParcelId = request.Id,
            TrackingNumber = request.TrackingNumber,
            Description = request.Description,
            RecipientName = request.RecipientName,
            Weight = request.Weight,
            Status = request.Status,
            ShippedAt = request.ShippedAt,
            BranchIds = request.BranchIds,
            Dimensions = request.Dimensions?.ToInput()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ParcelDto>>(
            p => ParcelDto.FromDomainModel(p),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteParcel(Guid id, CancellationToken cancellationToken)
    {
        var input = new DeleteParcelCommand
        {
            ParcelId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [HttpGet("{id:guid}/images")]
    public async Task<ActionResult<IReadOnlyList<ParcelPhotoDto>>> GetImages(
        Guid id,
        CancellationToken cancellationToken)
    {
        var parcelId = new ParcelId(id);
        var parcel = await parcelQueries.GetById(parcelId, cancellationToken);

        return await parcel.Match(
            _ => GetPhotos(parcelId, cancellationToken),
            () => Task.FromResult<ActionResult<IReadOnlyList<ParcelPhotoDto>>>(NotFound()));
    }

    private async Task<ActionResult<IReadOnlyList<ParcelPhotoDto>>> GetPhotos(
        ParcelId parcelId,
        CancellationToken cancellationToken)
    {
        var photos = await parcelPhotoQueries.GetByParcelId(parcelId, cancellationToken);
        var requestPath = fileStorageSettings.Value.RequestPath;

        return photos.Select(x => ParcelPhotoDto.FromDomainModel(x, requestPath)).ToList();
    }

    [HttpPost("{id:guid}/images")]
    public async Task<ActionResult<ParcelPhotoDto>> UploadImage(
        Guid id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var content = file.OpenReadStream();

        var input = new UploadParcelPhotoCommand
        {
            ParcelId = id,
            OriginalName = file.FileName,
            Length = file.Length,
            Content = content
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ParcelPhotoDto>>(
            p => StatusCode(StatusCodes.Status201Created,
                ParcelPhotoDto.FromDomainModel(p, fileStorageSettings.Value.RequestPath)),
            e => e.ToObjectResult());
    }
}
