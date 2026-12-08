using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Branches;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Branches;
using Tests.Data.Parcels;
using Xunit;

namespace Api.Tests.Integration.Branches;

public class BranchesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Branch _firstTestBranch = BranchesTestData.FirstTestBranch();
    private readonly Branch _secondTestBranch = BranchesTestData.SecondTestBranch();

    private const string BaseRoute = "branches";

    public BranchesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldCreateBranch()
    {
        // Arrange
        var request = new CreateBranchDto(
            Name: _firstTestBranch.Name,
            City: _firstTestBranch.City,
            Address: _firstTestBranch.Address);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<BranchDto>();
        responseDto.Should().NotBeNull();

        var dbBranch = await Context.Branches.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new BranchId(responseDto!.Id));

        dbBranch.Should().NotBeNull();
        dbBranch!.Name.Should().Be(_firstTestBranch.Name);
        dbBranch.City.Should().Be(_firstTestBranch.City);
        dbBranch.Address.Should().Be(_firstTestBranch.Address);
    }

    [Fact]
    public async Task ShouldNotCreateBranchBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateBranchDto(
            Name: _secondTestBranch.Name,
            City: _firstTestBranch.City,
            Address: _firstTestBranch.Address);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbBranches = await Context.Branches.AsNoTracking().ToListAsync();
        dbBranches.Should().ContainSingle();
    }

    [Fact]
    public async Task ShouldNotCreateBranchBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateBranchDto(Name: "", City: "", Address: "");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbBranches = await Context.Branches.AsNoTracking().ToListAsync();
        dbBranches.Should().ContainSingle();
    }

    [Fact]
    public async Task ShouldGetBranchById()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{_secondTestBranch.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<BranchDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestBranch.Id.Value);
        responseDto.Name.Should().Be(_secondTestBranch.Name);
        responseDto.City.Should().Be(_secondTestBranch.City);
        responseDto.Address.Should().Be(_secondTestBranch.Address);
    }

    [Fact]
    public async Task ShouldNotGetBranchBecauseBranchNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{BranchId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetAllBranches()
    {
        // Arrange
        await Context.Branches.AddAsync(_firstTestBranch);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var branches = await response.Content.ReadFromJsonAsync<List<BranchDto>>();
        branches.Should().NotBeNull();
        branches!.Select(x => x.Id).Should()
            .BeEquivalentTo([_firstTestBranch.Id.Value, _secondTestBranch.Id.Value]);
    }

    [Fact]
    public async Task ShouldDeleteBranch()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_secondTestBranch.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Branches.AnyAsync(x => x.Id == _secondTestBranch.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotDeleteBranchBecauseBranchNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{BranchId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Branches.AnyAsync(x => x.Id == _secondTestBranch.Id)).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldNotDeleteBranchBecauseBranchIsUsedInRoute()
    {
        // Arrange
        await Context.Parcels.AddAsync(ParcelsTestData.FirstTestParcel(_secondTestBranch.Id));
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_secondTestBranch.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await Context.Branches.AnyAsync(x => x.Id == _secondTestBranch.Id)).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldNotGetBranchBecauseIdIsEmpty()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{Guid.Empty}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    public async Task InitializeAsync()
    {
        await Context.Branches.AddAsync(_secondTestBranch);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await Context.Parcels.ExecuteDeleteAsync();
        await Context.Branches.ExecuteDeleteAsync();
        Context.ChangeTracker.Clear();
    }
}
