using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Parcels;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Parcels;
using Xunit;

namespace Api.Tests.Integration.Parcels;

public class ParcelsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Parcel _firstTestParcel;
    private readonly Parcel _secondTestParcel;
    private readonly Parcel _thirdTestParcel;

    private readonly string _createParcelRoute;
    private readonly string _updateParcelRoute;

    private readonly DateTime _shippedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public ParcelsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestParcel = ParcelsTestData.FirstTestParcel();
        _secondTestParcel = ParcelsTestData.SecondTestParcel();
        _thirdTestParcel = ParcelsTestData.ThirdTestParcel();

        _createParcelRoute = "parcels";
        _updateParcelRoute = $"parcels/{_secondTestParcel.Id}";
    }

    [Fact]
    public async Task ShouldCreateParcel()
    {
        // Arrange
        var request = new CreateParcelDto(
            TrackingNumber: _firstTestParcel.TrackingNumber,
            RecipientName: _firstTestParcel.RecipientName,
            Weight: _firstTestParcel.Weight);

        // Act
        var response = await Client.PostAsJsonAsync(_createParcelRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<ParcelDto>();
        responseDto.Should().NotBeNull();

        var dbParcel = await Context.Parcels.FirstOrDefaultAsync(x => x.Id == new ParcelId(responseDto!.Id));

        dbParcel.Should().NotBeNull();
        dbParcel!.TrackingNumber.Should().Be(_firstTestParcel.TrackingNumber);
        dbParcel.RecipientName.Should().Be(_firstTestParcel.RecipientName);
        dbParcel.Weight.Should().Be(_firstTestParcel.Weight);
        dbParcel.Status.Should().Be(ParcelStatus.Created);
        dbParcel.ShippedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotCreateParcelBecauseTrackingNumberAlreadyTaken()
    {
        // Arrange
        var request = new CreateParcelDto(
            TrackingNumber: _secondTestParcel.TrackingNumber,
            RecipientName: _firstTestParcel.RecipientName,
            Weight: _firstTestParcel.Weight);

        // Act
        var response = await Client.PostAsJsonAsync(_createParcelRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbParcel = await Context.Parcels.SingleAsync(x => x.TrackingNumber == _secondTestParcel.TrackingNumber);
        dbParcel.Id.Should().Be(_secondTestParcel.Id);
    }

    [Fact]
    public async Task ShouldNotCreateParcelBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateParcelDto(
            TrackingNumber: "",
            RecipientName: "",
            Weight: -1m);

        // Act
        var response = await Client.PostAsJsonAsync(_createParcelRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbParcels = await Context.Parcels.ToListAsync();
        dbParcels.Should().ContainSingle();
        dbParcels[0].Id.Should().Be(_secondTestParcel.Id);
    }

    [Fact]
    public async Task ShouldUpdateParcel()
    {
        // Arrange
        var request = new UpdateParcelDto(
            TrackingNumber: _thirdTestParcel.TrackingNumber,
            RecipientName: _thirdTestParcel.RecipientName,
            Weight: _thirdTestParcel.Weight,
            Status: ParcelStatus.InTransit,
            ShippedAt: _shippedAt);

        // Act
        var response = await Client.PutAsJsonAsync(_updateParcelRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<ParcelDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestParcel.Id.Value);

        var dbParcel = await Context.Parcels.FirstOrDefaultAsync(x => x.Id == _secondTestParcel.Id);

        dbParcel.Should().NotBeNull();
        dbParcel!.TrackingNumber.Should().Be(_thirdTestParcel.TrackingNumber);
        dbParcel.RecipientName.Should().Be(_thirdTestParcel.RecipientName);
        dbParcel.Weight.Should().Be(_thirdTestParcel.Weight);
        dbParcel.Status.Should().Be(ParcelStatus.InTransit);
        dbParcel.ShippedAt.Should().Be(_shippedAt);
    }

    [Fact]
    public async Task ShouldNotUpdateParcelBecauseTrackingNumberAlreadyTaken()
    {
        // Arrange
        await Context.Parcels.AddAsync(_firstTestParcel);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateParcelDto(
            TrackingNumber: _firstTestParcel.TrackingNumber,
            RecipientName: _thirdTestParcel.RecipientName,
            Weight: _thirdTestParcel.Weight,
            Status: ParcelStatus.InTransit,
            ShippedAt: _shippedAt);

        // Act
        var response = await Client.PutAsJsonAsync(_updateParcelRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbFirstParcel = await Context.Parcels.SingleAsync(x => x.Id == _firstTestParcel.Id);
        dbFirstParcel.TrackingNumber.Should().Be(_firstTestParcel.TrackingNumber);
        dbFirstParcel.RecipientName.Should().Be(_firstTestParcel.RecipientName);

        var dbSecondParcel = await Context.Parcels.SingleAsync(x => x.Id == _secondTestParcel.Id);
        dbSecondParcel.TrackingNumber.Should().Be(_secondTestParcel.TrackingNumber);
        dbSecondParcel.RecipientName.Should().Be(_secondTestParcel.RecipientName);
    }

    [Fact]
    public async Task ShouldNotUpdateParcelBecauseParcelNotFound()
    {
        // Arrange
        var request = new UpdateParcelDto(
            TrackingNumber: _thirdTestParcel.TrackingNumber,
            RecipientName: _thirdTestParcel.RecipientName,
            Weight: _thirdTestParcel.Weight,
            Status: ParcelStatus.InTransit,
            ShippedAt: _shippedAt);

        // Act
        var response = await Client.PutAsJsonAsync($"parcels/{ParcelId.New()}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteParcel()
    {
        // Act
        var response = await Client.DeleteAsync($"parcels/{_secondTestParcel.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbParcel = await Context.Parcels.FirstOrDefaultAsync(x => x.Id == _secondTestParcel.Id);
        dbParcel.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteParcelBecauseParcelNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"parcels/{ParcelId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbParcel = await Context.Parcels.FirstOrDefaultAsync(x => x.Id == _secondTestParcel.Id);
        dbParcel.Should().NotBeNull();
    }

    public async Task InitializeAsync()
    {
        await Context.Parcels.AddAsync(_secondTestParcel);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Parcels.RemoveRange(Context.Parcels);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}
