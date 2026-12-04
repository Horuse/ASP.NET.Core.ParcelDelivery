using Api.Dtos;
using Api.Modules.Errors;
using Application.Branches.Commands;
using Application.Common.Interfaces.Queries;
using Domain.Branches;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("branches")]
[ApiController]
public class BranchesController(ISender sender, IBranchQueries branchQueries) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BranchDto>> GetBranch(Guid id, CancellationToken cancellationToken)
    {
        var branch = await branchQueries.GetById(new BranchId(id), cancellationToken);

        return branch.Match<ActionResult<BranchDto>>(
            b => BranchDto.FromDomainModel(b),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<BranchDto>> CreateBranch(
        [FromBody] CreateBranchDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateBranchCommand
        {
            Name = request.Name,
            City = request.City,
            Address = request.Address
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<BranchDto>>(
            b => CreatedAtAction(nameof(GetBranch), new { id = b.Id.Value }, BranchDto.FromDomainModel(b)),
            e => e.ToObjectResult());
    }
}
