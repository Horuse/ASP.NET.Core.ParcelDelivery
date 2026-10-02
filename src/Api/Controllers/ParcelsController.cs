using Api.Dtos;
using Application.Parcels.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("parcels")]
[ApiController]
public class ParcelsController(IParcelService parcelService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ParcelDto>>> GetParcels(CancellationToken cancellationToken)
    {
        var parcels = await parcelService.GetParcels(cancellationToken);
        return parcels.Select(ParcelDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ParcelDto>> GetParcel(Guid id, CancellationToken cancellationToken)
    {
        var parcel = await parcelService.GetParcel(id, cancellationToken);
        if (parcel is null)
            return NotFound();

        return ParcelDto.FromDomainModel(parcel);
    }

    [HttpPost]
    public async Task<ActionResult<ParcelDto>> CreateParcel(
        [FromBody] CreateParcelDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var parcel = await parcelService.Add(request.RecipientName, request.Weight, cancellationToken);
            var dto = ParcelDto.FromDomainModel(parcel);

            return CreatedAtAction(nameof(GetParcel), new { id = dto.Id }, dto);
        }
        catch (ArgumentException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ParcelDto>> UpdateParcel(
        Guid id,
        [FromBody] UpdateParcelDto request,
        CancellationToken cancellationToken)
    {
        var parcel = await parcelService.Update(
            id, request.RecipientName, request.Weight, request.Status, request.ShippedAt, cancellationToken);
        if (parcel is null)
            return NotFound();

        return ParcelDto.FromDomainModel(parcel);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteParcel(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await parcelService.Delete(id, cancellationToken);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
