using CatalogService.Cache;
using CatalogService.Clients;
using CatalogService.Controllers;
using CatalogService.Models;
using CatalogService.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CatalogService.Tests.Controllers;

public class NearbyControllerTests
{
    private readonly Mock<IDatabaseApiClient> _databaseApiClientMock = new();
    private readonly Mock<IGeocodingService> _geocodingServiceMock = new();

    [Fact]
    public async Task GetNearby_UsesRealCatalogVenues_AndFiltersByRadius()
    {
        var nearbyVenueId = Guid.NewGuid();
        var farVenueId = Guid.NewGuid();

        _databaseApiClientMock
            .Setup(c => c.GetAventuraVenuesAsync())
            .ReturnsAsync(
            [
                new VenueResponse(nearbyVenueId, "Near Theater", "Near Street, Sao Paulo", true),
                new VenueResponse(nearbyVenueId, "Near Theater", "Near Street, Sao Paulo", true),
                new VenueResponse(farVenueId, "Far Theater", "Far Avenue, Rio de Janeiro", true),
            ]);

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Near Street, Sao Paulo"))
            .ReturnsAsync(new GeoCoordinates(-23.5505, -46.6333, "Near Street, Sao Paulo"));

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Far Avenue, Rio de Janeiro"))
            .ReturnsAsync(new GeoCoordinates(-22.9068, -43.1729, "Far Avenue, Rio de Janeiro"));

        var sut = CreateSut();

        var result = await sut.GetNearby(-23.5505, -46.6333, radiusKm: 10);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeAssignableTo<IEnumerable<NearbyTheaterDto>>().Subject.ToList();

        body.Should().ContainSingle();
        body[0].Id.Should().Be(nearbyVenueId.ToString());
        body[0].Name.Should().Be("Near Theater");
        body[0].Address.Should().Be("Near Street, Sao Paulo");
        body[0].DistanceKm.Should().Be(0);

        _geocodingServiceMock.Verify(g => g.GetCoordinatesAsync("Near Street, Sao Paulo"), Times.Once);
    }

    [Fact]
    public async Task GetNearby_UsesAventuraVenuesEndpoint()
    {
        var firstVenueId = Guid.NewGuid();
        var secondVenueId = Guid.NewGuid();

        _databaseApiClientMock
            .Setup(c => c.GetAventuraVenuesAsync())
            .ReturnsAsync(
            [
                new VenueResponse(firstVenueId, "Teatro A", "Rua A, Sao Paulo", true),
                new VenueResponse(secondVenueId, "Teatro B", "Rua B, Sao Paulo", true),
            ]);

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Rua A, Sao Paulo"))
            .ReturnsAsync(new GeoCoordinates(-23.5505, -46.6333, "Rua A, Sao Paulo"));

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Rua B, Sao Paulo"))
            .ReturnsAsync(new GeoCoordinates(-23.5510, -46.6333, "Rua B, Sao Paulo"));

        var sut = CreateSut();

        var result = await sut.GetNearby(-23.5505, -46.6333, radiusKm: 10);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeAssignableTo<IEnumerable<NearbyTheaterDto>>().Subject.ToList();

        body.Should().HaveCount(2);
        _databaseApiClientMock.Verify(c => c.GetAventuraVenuesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetNearby_WhenDatabaseApiFails_ReturnsBadGateway()
    {
        _databaseApiClientMock
            .Setup(c => c.GetAventuraVenuesAsync())
            .ThrowsAsync(new HttpRequestException("database unavailable"));

        var sut = CreateSut();

        var result = await sut.GetNearby(-23.5505, -46.6333);

        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(502);
    }

    [Fact]
    public async Task GetNearby_ExcludesNonAventuraVenues()
    {
        var aventuraVenueId = Guid.NewGuid();

        _databaseApiClientMock
            .Setup(c => c.GetAventuraVenuesAsync())
            .ReturnsAsync(
            [
                new VenueResponse(aventuraVenueId, "Aventura Theater", "Rua Aventura, Sao Paulo", true),
            ]);

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Rua Aventura, Sao Paulo"))
            .ReturnsAsync(new GeoCoordinates(-23.5505, -46.6333, "Rua Aventura, Sao Paulo"));

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Outside Theater, Rua Fora, Sao Paulo"))
            .ReturnsAsync(new GeoCoordinates(-23.5505, -46.6333, "Rua Fora, Sao Paulo"));

        var sut = CreateSut();

        var result = await sut.GetNearby(-23.5505, -46.6333, radiusKm: 10);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeAssignableTo<IEnumerable<NearbyTheaterDto>>().Subject.ToList();

        body.Should().ContainSingle();
        body[0].Id.Should().Be(aventuraVenueId.ToString());
        _geocodingServiceMock.Verify(g => g.GetCoordinatesAsync("Outside Theater, Rua Fora, Sao Paulo"), Times.Never);
    }

    [Fact]
    public async Task GetNearby_WhenAddressGeocoderFails_TriesVenueName()
    {
        var venueId = Guid.NewGuid();

        _databaseApiClientMock
            .Setup(c => c.GetAventuraVenuesAsync())
            .ReturnsAsync(
            [
                new VenueResponse(venueId, "Teatro Youtube", "Avenida Paulista, 2073, Sao Paulo, SP", true),
            ]);

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Avenida Paulista, 2073, Sao Paulo, SP"))
            .ReturnsAsync((GeoCoordinates?)null);

        _geocodingServiceMock
            .Setup(g => g.GetCoordinatesAsync("Teatro Youtube"))
            .ReturnsAsync(new GeoCoordinates(-23.5577, -46.6608, "Teatro Youtube, Sao Paulo"));

        var sut = CreateSut();

        var result = await sut.GetNearby(-23.5505, -46.6333, radiusKm: 10);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeAssignableTo<IEnumerable<NearbyTheaterDto>>().Subject.ToList();

        body.Should().ContainSingle();
        body[0].Name.Should().Be("Teatro Youtube");
        body[0].FormattedAddress.Should().Be("Teatro Youtube, Sao Paulo");
    }

    [Fact]
    public async Task GetNearby_WithInvalidCoordinates_ReturnsBadRequest()
    {
        var sut = CreateSut();

        var result = await sut.GetNearby(0, 0);

        result.Should().BeOfType<BadRequestObjectResult>();
        _databaseApiClientMock.Verify(c => c.GetAventuraVenuesAsync(), Times.Never);
    }

    private NearbyController CreateSut()
    {
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var vhsCache = new VhsCache(cache, NullLogger<VhsCache>.Instance);

        return new NearbyController(
            _databaseApiClientMock.Object,
            _geocodingServiceMock.Object,
            vhsCache,
            NullLogger<NearbyController>.Instance);
    }
}
