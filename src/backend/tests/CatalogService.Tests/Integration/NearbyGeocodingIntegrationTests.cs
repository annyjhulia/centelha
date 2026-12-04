using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using CatalogService.Clients;
using CatalogService.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Testcontainers.Redis;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace CatalogService.Tests.Integration;

public sealed class NearbyGeocodingIntegrationTests : IAsyncLifetime
{
    private readonly RedisContainer _redisContainer = new RedisBuilder().Build();
    private readonly WireMockServer _wireMock = WireMockServer.Start();
    private readonly Mock<IDatabaseApiClient> _databaseApiClientMock = new();

    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    private const double UserLat = -22.9068;
    private const double UserLng = -43.1729;

    private const string NominatimSuccessBody =
        "[{\"lat\":\"-22.9030\",\"lon\":\"-43.1733\",\"display_name\":\"Teatro, Botafogo, Rio de Janeiro, RJ\"}]";

    private static string NearbyUrl(double lat, double lng, double radiusKm = 50) =>
        string.Create(CultureInfo.InvariantCulture, $"/api/nearby?lat={lat}&lng={lng}&radiusKm={radiusKm}");

    public async Task InitializeAsync()
    {
        await _redisContainer.StartAsync();

        Environment.SetEnvironmentVariable("Nominatim__BaseUrl", $"{_wireMock.Url}/search");
        Environment.SetEnvironmentVariable("Nominatim__RateLimitDelayMs", "0");

        _factory = BuildFactory();
        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        _wireMock.Stop();
        await _redisContainer.StopAsync();

        Environment.SetEnvironmentVariable("Nominatim__BaseUrl", null);
        Environment.SetEnvironmentVariable("Nominatim__RateLimitDelayMs", null);
    }

    private WebApplicationFactory<Program> BuildFactory() =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IDistributedCache>();
                    services.AddStackExchangeRedisCache(opts =>
                        opts.Configuration = _redisContainer.GetConnectionString());

                    services.RemoveAll<IDatabaseApiClient>();
                    services.AddScoped(_ => _databaseApiClientMock.Object);
                });
            });

    [Fact]
    public async Task GetNearby_WhenNominatimReturnsCoordinates_ReturnsVenuesOrderedByDistance()
    {
        ArrangeCatalogVenues();
        ArrangeNominatim(HttpStatusCode.OK, NominatimSuccessBody);

        var response = await _client.GetAsync(NearbyUrl(UserLat, UserLng));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var venues = await response.Content.ReadFromJsonAsync<List<NearbyTheaterDto>>();
        venues.Should().NotBeNull().And.HaveCount(3);
        venues!.Should().BeInAscendingOrder(v => v.DistanceKm);

        foreach (var venue in venues)
        {
            venue.Id.Should().NotBeNullOrEmpty();
            venue.Name.Should().NotBeNullOrEmpty();
            venue.Address.Should().NotBeNullOrEmpty();
            venue.DistanceKm.Should().BeGreaterThanOrEqualTo(0);
            venue.FormattedAddress.Should().NotBeNullOrEmpty();
        }

        _wireMock.LogEntries.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetNearby_WhenNominatimUnavailable_ReturnsEmptyListWithStatus200()
    {
        ArrangeCatalogVenues();
        ArrangeNominatim(HttpStatusCode.ServiceUnavailable, "Service Unavailable");

        var response = await _client.GetAsync(NearbyUrl(UserLat, UserLng));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var venues = await response.Content.ReadFromJsonAsync<List<NearbyTheaterDto>>();
        venues.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public async Task GetNearby_OnSecondRequest_UsesRedisCacheWithoutContactingNominatim()
    {
        ArrangeCatalogVenues();
        ArrangeNominatim(HttpStatusCode.OK, NominatimSuccessBody);
        var url = NearbyUrl(UserLat, UserLng);

        var firstResponse = await _client.GetAsync(url);
        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        _wireMock.LogEntries.Should().HaveCount(3);

        _wireMock.ResetLogEntries();

        var secondResponse = await _client.GetAsync(url);
        secondResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        _wireMock.LogEntries.Should().BeEmpty(
            "the VhsCache must serve the coordinates from Redis without re-contacting Nominatim");

        var first = await firstResponse.Content.ReadFromJsonAsync<List<NearbyTheaterDto>>();
        var second = await secondResponse.Content.ReadFromJsonAsync<List<NearbyTheaterDto>>();
        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public async Task GetNearby_WhenZeroZeroCoordinate_ReturnsBadRequestWithoutCallingDependencies()
    {
        _wireMock.Reset();

        var response = await _client.GetAsync(NearbyUrl(0, 0));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        _wireMock.LogEntries.Should().BeEmpty();
        _databaseApiClientMock.Verify(c => c.GetShowsAsync(It.IsAny<ShowsQueryParams>()), Times.Never);
        _databaseApiClientMock.Verify(c => c.GetAventuraVenuesAsync(), Times.Never);
    }

    private void ArrangeCatalogVenues()
    {
        _databaseApiClientMock.Reset();
        _databaseApiClientMock
            .Setup(c => c.GetAventuraVenuesAsync())
            .ReturnsAsync(
            [
                new VenueResponse(Guid.NewGuid(), "Teatro Adolpho Bloch", "Rua do Russel, Rio de Janeiro", true),
                new VenueResponse(Guid.NewGuid(), "Teatro Prudential", "Rua do Russel, Rio de Janeiro", true),
                new VenueResponse(Guid.NewGuid(), "Teatro Riachuelo RJ", "Rua do Passeio, Rio de Janeiro", true),
            ]);
    }

    private void ArrangeNominatim(HttpStatusCode statusCode, string body)
    {
        _wireMock.Reset();
        _wireMock
            .Given(Request.Create().WithPath("/search").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode((int)statusCode)
                .WithBody(body)
                .WithHeader("Content-Type", "application/json"));
    }
}
