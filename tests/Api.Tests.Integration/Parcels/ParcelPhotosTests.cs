using System.Net;
using System.Net.Http.Headers;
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

public class ParcelPhotosTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Branch _testBranch = BranchesTestData.FirstTestBranch();
    private readonly Parcel _testParcel;

    public ParcelPhotosTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testParcel = ParcelsTestData.FirstTestParcel(_testBranch.Id);
    }

    [Fact]
    public async Task ShouldUploadPhoto()
    {
        // Arrange
        using var content = CreateFileContent("label.png");

        // Act
        var response = await Client.PostAsync($"parcels/{_testParcel.Id}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<ParcelPhotoDto>();
        responseDto.Should().NotBeNull();

        var dbPhoto = await Context.ParcelPhotos.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new ParcelPhotoId(responseDto!.Id));

        dbPhoto.Should().NotBeNull();
        dbPhoto!.ParcelId.Should().Be(_testParcel.Id);
        dbPhoto.OriginalName.Should().Be("label.png");

        Factory.FileStorage.Files.Should().ContainKey($"{_testParcel.Id}/{dbPhoto.Id}.png");
    }

    [Fact]
    public async Task ShouldNotUploadPhotoBecauseParcelNotFound()
    {
        // Arrange
        using var content = CreateFileContent("label.png");

        // Act
        var response = await Client.PostAsync($"parcels/{ParcelId.New()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.ParcelPhotos.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnPhotosWithParcel()
    {
        // Arrange
        var photo = ParcelsTestData.TestPhoto(_testParcel.Id);
        await Context.ParcelPhotos.AddAsync(photo);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync($"parcels/{_testParcel.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var parcel = await response.Content.ReadFromJsonAsync<ParcelDto>();
        var dto = parcel!.Photos.Should().ContainSingle().Subject;
        dto.Id.Should().Be(photo.Id.Value);
        dto.OriginalName.Should().Be(photo.OriginalName);
        dto.Url.Should().Be($"/uploads/{_testParcel.Id}/{photo.Id}.jpg");
    }

    [Fact]
    public async Task ShouldReturnPhotosInParcelsList()
    {
        // Arrange
        var photo = ParcelsTestData.TestPhoto(_testParcel.Id);
        await Context.ParcelPhotos.AddAsync(photo);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync("parcels");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<PagedResultDto<ParcelDto>>();
        var parcel = page!.Items.Should().ContainSingle().Subject;
        parcel.Photos.Select(x => x.Id).Should().Equal(photo.Id.Value);
    }

    private static MultipartFormDataContent CreateFileContent(string fileName)
    {
        var file = new ByteArrayContent([1, 2, 3, 4]);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        return new MultipartFormDataContent { { file, "file", fileName } };
    }

    public async Task InitializeAsync()
    {
        await Context.Branches.AddAsync(_testBranch);
        await Context.Parcels.AddAsync(_testParcel);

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
