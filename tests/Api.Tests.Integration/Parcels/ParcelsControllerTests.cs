using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Branches;
using Domain.Parcels;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Branches;
using Tests.Data.Parcels;
using Xunit;

namespace Api.Tests.Integration.Parcels;

public class ParcelsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Branch _firstTestBranch = BranchesTestData.FirstTestBranch();
    private readonly Branch _secondTestBranch = BranchesTestData.SecondTestBranch();
    private readonly Branch _thirdTestBranch = BranchesTestData.ThirdTestBranch();

    private readonly Parcel _firstTestParcel;
    private readonly Parcel _secondTestParcel;
    private readonly Parcel _thirdTestParcel;

    private const string BaseRoute = "parcels";

    private readonly DateTime _shippedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public ParcelsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestParcel = ParcelsTestData.FirstTestParcel(_firstTestBranch.Id, _thirdTestBranch.Id);
        _secondTestParcel = ParcelsTestData.SecondTestParcel(_firstTestBranch.Id, _secondTestBranch.Id);
        _thirdTestParcel = ParcelsTestData.ThirdTestParcel(_thirdTestBranch.Id);
    }

    [Fact]
    public async Task ShouldGetParcelsWithRoute()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedResultDto<ParcelDto>>();
        page.Should().NotBeNull();
        page!.TotalCount.Should().Be(1);

        var parcel = page.Items.Should().ContainSingle().Subject;
        parcel.Id.Should().Be(_secondTestParcel.Id.Value);
        parcel.Route.Select(x => x.BranchId).Should()
            .Equal(_firstTestBranch.Id.Value, _secondTestBranch.Id.Value);
        parcel.Route.Select(x => x.BranchName).Should()
            .Equal(_firstTestBranch.Name, _secondTestBranch.Name);
    }

    [Fact]
    public async Task ShouldCreateParcel()
    {
        // Arrange
        var request = new CreateParcelDto(
            TrackingNumber: _firstTestParcel.TrackingNumber,
            Description: _firstTestParcel.Description,
            RecipientName: _firstTestParcel.RecipientName,
            Weight: _firstTestParcel.Weight,
            BranchIds: [_firstTestBranch.Id.Value, _thirdTestBranch.Id.Value],
            Dimensions: ParcelDimensionsDto.FromDomainModel(_firstTestParcel.Dimensions));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<ParcelDto>();
        responseDto.Should().NotBeNull();

        var parcelId = new ParcelId(responseDto!.Id);
        var dbParcel = await Context.Parcels.AsNoTracking()
            .Include(x => x.Route)
            .FirstOrDefaultAsync(x => x.Id == parcelId);

        dbParcel.Should().NotBeNull();
        dbParcel!.TrackingNumber.Should().Be(_firstTestParcel.TrackingNumber);
        dbParcel.Description.Should().Be(_firstTestParcel.Description);
        dbParcel.RecipientName.Should().Be(_firstTestParcel.RecipientName);
        dbParcel.Weight.Should().Be(_firstTestParcel.Weight);
        dbParcel.Status.Should().Be(ParcelStatus.Created);
        dbParcel.Dimensions.LengthCm.Should().Be(_firstTestParcel.Dimensions.LengthCm);
        dbParcel.Dimensions.WidthCm.Should().Be(_firstTestParcel.Dimensions.WidthCm);
        dbParcel.Dimensions.HeightCm.Should().Be(_firstTestParcel.Dimensions.HeightCm);
        dbParcel.Dimensions.DeclaredValue.Should().Be(_firstTestParcel.Dimensions.DeclaredValue);
        dbParcel.Route.OrderBy(x => x.StopOrder).Select(x => x.BranchId).Should()
            .Equal(_firstTestBranch.Id, _thirdTestBranch.Id);

        Factory.NotificationService.CreatedParcels.Should().Contain(parcelId);
    }

    [Fact]
    public async Task ShouldNotCreateParcelBecauseBranchNotFound()
    {
        // Arrange
        var unknownBranchId = BranchId.New();
        var request = new CreateParcelDto(
            TrackingNumber: _firstTestParcel.TrackingNumber,
            Description: _firstTestParcel.Description,
            RecipientName: _firstTestParcel.RecipientName,
            Weight: _firstTestParcel.Weight,
            BranchIds: [_firstTestBranch.Id.Value, unknownBranchId.Value],
            Dimensions: null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(unknownBranchId.ToString());

        var exists = await Context.Parcels.AnyAsync(x => x.TrackingNumber == _firstTestParcel.TrackingNumber);
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotCreateParcelBecauseTrackingNumberAlreadyTaken()
    {
        // Arrange
        var request = new CreateParcelDto(
            TrackingNumber: _secondTestParcel.TrackingNumber,
            Description: _firstTestParcel.Description,
            RecipientName: _firstTestParcel.RecipientName,
            Weight: _firstTestParcel.Weight,
            BranchIds: [_firstTestBranch.Id.Value],
            Dimensions: null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbParcel = await Context.Parcels.AsNoTracking()
            .SingleAsync(x => x.TrackingNumber == _secondTestParcel.TrackingNumber);
        dbParcel.Id.Should().Be(_secondTestParcel.Id);
    }

    [Fact]
    public async Task ShouldNotCreateParcelBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateParcelDto(
            TrackingNumber: "",
            Description: "",
            RecipientName: "",
            Weight: -1m,
            BranchIds: [],
            Dimensions: null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbParcels = await Context.Parcels.AsNoTracking().ToListAsync();
        dbParcels.Should().ContainSingle();
    }

    [Fact]
    public async Task ShouldUpdateParcel()
    {
        // Arrange
        var request = new UpdateParcelDto(
            Id: _secondTestParcel.Id.Value,
            TrackingNumber: _thirdTestParcel.TrackingNumber,
            Description: _thirdTestParcel.Description,
            RecipientName: _thirdTestParcel.RecipientName,
            Weight: _thirdTestParcel.Weight,
            Status: ParcelStatus.InTransit,
            ShippedAt: _shippedAt,
            BranchIds: [_secondTestBranch.Id.Value, _thirdTestBranch.Id.Value],
            Dimensions: ParcelDimensionsDto.FromDomainModel(_thirdTestParcel.Dimensions));

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbParcel = await Context.Parcels.AsNoTracking()
            .Include(x => x.Route)
            .FirstOrDefaultAsync(x => x.Id == _secondTestParcel.Id);

        dbParcel.Should().NotBeNull();
        dbParcel!.TrackingNumber.Should().Be(_thirdTestParcel.TrackingNumber);
        dbParcel.Description.Should().Be(_thirdTestParcel.Description);
        dbParcel.RecipientName.Should().Be(_thirdTestParcel.RecipientName);
        dbParcel.Weight.Should().Be(_thirdTestParcel.Weight);
        dbParcel.Status.Should().Be(ParcelStatus.InTransit);
        dbParcel.ShippedAt.Should().Be(_shippedAt);
        dbParcel.UpdatedAt.Should().NotBeNull();
        dbParcel.Dimensions.DeclaredValue.Should().Be(_thirdTestParcel.Dimensions.DeclaredValue);
        dbParcel.Route.OrderBy(x => x.StopOrder).Select(x => x.BranchId).Should()
            .Equal(_secondTestBranch.Id, _thirdTestBranch.Id);
    }

    [Fact]
    public async Task ShouldNotUpdateParcelBecauseTrackingNumberAlreadyTaken()
    {
        // Arrange
        await Context.Parcels.AddAsync(_firstTestParcel);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = UpdateRequest(_secondTestParcel.Id.Value, _firstTestParcel.TrackingNumber,
            [_firstTestBranch.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbSecondParcel = await Context.Parcels.AsNoTracking().SingleAsync(x => x.Id == _secondTestParcel.Id);
        dbSecondParcel.TrackingNumber.Should().Be(_secondTestParcel.TrackingNumber);
    }

    [Fact]
    public async Task ShouldNotUpdateParcelBecauseBranchNotFound()
    {
        // Arrange
        var request = UpdateRequest(_secondTestParcel.Id.Value, _thirdTestParcel.TrackingNumber,
            [_thirdTestBranch.Id.Value, BranchId.New().Value]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbParcel = await Context.Parcels.AsNoTracking()
            .Include(x => x.Route)
            .SingleAsync(x => x.Id == _secondTestParcel.Id);
        dbParcel.TrackingNumber.Should().Be(_secondTestParcel.TrackingNumber);
        dbParcel.Route.Select(x => x.BranchId).Should()
            .BeEquivalentTo([_firstTestBranch.Id, _secondTestBranch.Id]);
    }

    [Fact]
    public async Task ShouldNotUpdateParcelBecauseParcelNotFound()
    {
        // Arrange
        var request = UpdateRequest(ParcelId.New().Value, _thirdTestParcel.TrackingNumber,
            [_thirdTestBranch.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteParcelWithRouteAndPhotos()
    {
        // Arrange
        await Context.ParcelPhotos.AddAsync(ParcelsTestData.TestPhoto(_secondTestParcel.Id));
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_secondTestParcel.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Parcels.AnyAsync(x => x.Id == _secondTestParcel.Id)).Should().BeFalse();
        (await Context.ParcelBranches.AnyAsync(x => x.ParcelId == _secondTestParcel.Id)).Should().BeFalse();
        (await Context.ParcelPhotos.AnyAsync(x => x.ParcelId == _secondTestParcel.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotDeleteParcelBecauseParcelNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{ParcelId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Parcels.AnyAsync(x => x.Id == _secondTestParcel.Id)).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldTrackParcel()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/track/{_secondTestParcel.TrackingNumber}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tracking = await response.Content.ReadFromJsonAsync<ParcelTrackingDto>();
        tracking.Should().NotBeNull();
        tracking!.TrackingNumber.Should().Be(_secondTestParcel.TrackingNumber);
        tracking.Status.Should().Be(ParcelStatus.Created);
        tracking.Route.Select(x => x.StopOrder).Should().Equal(1, 2);
        tracking.Route.Select(x => x.BranchName).Should().Equal(_firstTestBranch.Name, _secondTestBranch.Name);
    }

    [Fact]
    public async Task ShouldNotTrackParcelBecauseParcelNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/track/99999999999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldFilterParcelsByStatus()
    {
        // Arrange
        _firstTestParcel.UpdateDetails(_firstTestParcel.TrackingNumber, _firstTestParcel.Description,
            _firstTestParcel.RecipientName, _firstTestParcel.Weight, ParcelStatus.InTransit, _shippedAt,
            _firstTestParcel.Dimensions, [_firstTestBranch.Id, _thirdTestBranch.Id]);
        await Context.Parcels.AddAsync(_firstTestParcel);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}?status={ParcelStatus.InTransit}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedResultDto<ParcelDto>>();
        page!.TotalCount.Should().Be(1);
        page.Items.Should().ContainSingle().Which.Id.Should().Be(_firstTestParcel.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterParcelsByBranch()
    {
        // Arrange
        await Context.Parcels.AddRangeAsync(_firstTestParcel, _thirdTestParcel);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}?branchId={_thirdTestBranch.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedResultDto<ParcelDto>>();
        page!.TotalCount.Should().Be(2);
        page.Items.Select(x => x.Id).Should()
            .BeEquivalentTo([_firstTestParcel.Id.Value, _thirdTestParcel.Id.Value]);
    }

    [Fact]
    public async Task ShouldPaginateParcels()
    {
        // Arrange
        await Context.Parcels.AddRangeAsync(_firstTestParcel, _thirdTestParcel);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}?page=2&pageSize=2");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedResultDto<ParcelDto>>();
        page!.TotalCount.Should().Be(3);
        page.Page.Should().Be(2);
        page.PageSize.Should().Be(2);
        page.Items.Should().ContainSingle();
    }

    [Fact]
    public async Task ShouldNotGetParcelsBecausePageSizeIsInvalid()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}?page=0&pageSize=500");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotGetParcelBecauseIdIsEmpty()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{Guid.Empty}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private UpdateParcelDto UpdateRequest(Guid id, string trackingNumber, IReadOnlyList<Guid> branchIds)
        => new(
            Id: id,
            TrackingNumber: trackingNumber,
            Description: _thirdTestParcel.Description,
            RecipientName: _thirdTestParcel.RecipientName,
            Weight: _thirdTestParcel.Weight,
            Status: ParcelStatus.InTransit,
            ShippedAt: _shippedAt,
            BranchIds: branchIds,
            Dimensions: null);

    public async Task InitializeAsync()
    {
        await Context.Branches.AddRangeAsync(_firstTestBranch, _secondTestBranch, _thirdTestBranch);
        await Context.Parcels.AddAsync(_secondTestParcel);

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
