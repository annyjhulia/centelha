using System.Net;
using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RecommendationService.Clients;
using RecommendationService.Models;
using RecommendationService.Services;
using Xunit;

namespace RecommendationService.Tests.Clients;

public class CatalogVenueLocatorTests
{
    [Fact]
    public async Task ResolveAsync_WithNumericHistoricalItemId_QueriesCatalogBySourceItemId()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(new
        {
            sourceItemId = 3,
            venues = new[]
            {
                new { name = "Source Theater" }
            }
        }));
        var geocoder = new Mock<IGeocoder>();
        geocoder
            .Setup(g => g.GeocodeAsync("Source Theater", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Coordinates(-23.55, -46.63));

        var sut = BuildSut(handler, geocoder.Object);

        var result = await sut.ResolveAsync(["3"], CancellationToken.None);

        handler.Requests.Should().ContainSingle();
        handler.Requests[0].RequestUri!.PathAndQuery.Should().Be("/shows/source/3");
        result.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new VenueLocation("3", "Source Theater", -23.55, -46.63));
    }

    [Fact]
    public async Task ResolveAsync_WithGuidItemId_QueriesCatalogById()
    {
        var showId = Guid.NewGuid();
        var handler = new StubHttpMessageHandler(_ => JsonResponse(new
        {
            venues = new[]
            {
                new { name = "Guid Theater" }
            }
        }));
        var geocoder = new Mock<IGeocoder>();
        geocoder
            .Setup(g => g.GeocodeAsync("Guid Theater", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Coordinates(-22.9, -43.2));

        var sut = BuildSut(handler, geocoder.Object);

        await sut.ResolveAsync([showId.ToString()], CancellationToken.None);

        handler.Requests.Should().ContainSingle();
        handler.Requests[0].RequestUri!.PathAndQuery.Should().Be($"/shows/{showId}");
    }

    private static CatalogVenueLocator BuildSut(HttpMessageHandler handler, IGeocoder geocoder) =>
        new(
            new HttpClient(handler) { BaseAddress = new Uri("http://catalog-service/") },
            geocoder,
            NullLogger<CatalogVenueLocator>.Instance);

    private static HttpResponseMessage JsonResponse<T>(T value) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(value, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
                System.Text.Encoding.UTF8,
                "application/json")
        };

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handle)
        : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(handle(request));
        }
    }
}
