using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Parcels.Commands;
using Domain.Parcels;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("parcels")]
[ApiController]
public class ParcelsController(ISender sender, IParcelQueries parcelQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ParcelDto>>> GetParcels(CancellationToken cancellationToken)
    {
        var parcels = await parcelQueries.GetAll(cancellationToken);
        return parcels.Select(ParcelDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ParcelDto>> GetParcel(Guid id, CancellationToken cancellationToken)
    {
        var parcel = await parcelQueries.GetById(new ParcelId(id), cancellationToken);

        return parcel.Match<ActionResult<ParcelDto>>(
            p => ParcelDto.FromDomainModel(p),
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
            RecipientName = request.RecipientName,
            Weight = request.Weight
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ParcelDto>>(
            p => CreatedAtAction(nameof(GetParcel), new { id = p.Id.Value }, ParcelDto.FromDomainModel(p)),
            e => e.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ParcelDto>> UpdateParcel(
        Guid id,
        [FromBody] UpdateParcelDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateParcelCommand
        {
            ParcelId = id,
            TrackingNumber = request.TrackingNumber,
            RecipientName = request.RecipientName,
            Weight = request.Weight,
            Status = request.Status,
            ShippedAt = request.ShippedAt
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
}
