using System.Net;
using System.Text.Json;
using CatalogService.Clients;
using CatalogService.Models;
using FluentAssertions;
using Xunit;

namespace CatalogService.Tests.Clients;

public class DatabaseApiClientTests
{
    [Fact]
    public async Task GetShowsAsync_SendsFiltersAndPaginationToDatabaseApi()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(new PagedResult<ShowResponse>(
            [],
            new PaginationInfo(2, 5, 0, 0)
        )));
        var sut = BuildClient(handler);

        var result = await sut.GetShowsAsync(new ShowsQueryParams
        {
            Title = "rei",
            Genre = "Musical",
            Page = 2,
            PageSize = 5
        });

        result.Pagination.Page.Should().Be(2);
        handler.Requests.Should().ContainSingle();
        handler.Requests[0].RequestUri!.PathAndQuery.Should().Contain("/shows?");
        handler.Requests[0].RequestUri!.Query.Should().Contain("title=rei");
        handler.Requests[0].RequestUri!.Query.Should().Contain("genre=Musical");
        handler.Requests[0].RequestUri!.Query.Should().Contain("page=2");
        handler.Requests[0].RequestUri!.Query.Should().Contain("pageSize=5");
    }

    [Fact]
    public async Task GetShowByIdAsync_WhenDatabaseApiReturns404_ReturnsNull()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        var sut = BuildClient(handler);

        var result = await sut.GetShowByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetShowsAsync_WhenVenueOmitsAventuraVenue_DefaultsToFalse()
    {
        var json = """
        {
          "data": [
            {
              "id": "11111111-1111-1111-1111-111111111111",
              "sourceItemId": 1,
              "title": "Show",
              "description": "Description",
              "aventuraProduction": false,
              "startDate": "2026-06-01T00:00:00",
              "endDate": null,
              "purchaseLink": null,
              "genres": ["Outros"],
              "venues": [
                {
                  "id": "22222222-2222-2222-2222-222222222222",
                  "name": "Teatro",
                  "address": "Address"
                }
              ],
              "ratingAverage": null,
              "ratingCount": 0,
              "createdAt": "2026-01-01T00:00:00"
            }
          ],
          "pagination": { "page": 1, "pageSize": 10, "totalItems": 1, "totalPages": 1 }
        }
        """;
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        });
        var sut = BuildClient(handler);

        var result = await sut.GetShowsAsync(new ShowsQueryParams());

        result.Data.Single().Venues.Single().AventuraVenue.Should().BeFalse();
    }

    [Fact]
    public async Task GetAventuraVenuesAsync_CallsAventuraVenuesEndpoint()
    {
        var venueId = Guid.NewGuid();
        var handler = new StubHttpMessageHandler(_ => JsonResponse(new List<VenueResponse>
        {
            new(venueId, "Teatro Youtube", "Avenida Paulista, 2073, Sao Paulo, SP", true)
        }));
        var sut = BuildClient(handler);

        var result = await sut.GetAventuraVenuesAsync();

        result.Should().ContainSingle(v =>
            v.Id == venueId &&
            v.Name == "Teatro Youtube" &&
            v.AventuraVenue);
        handler.Requests.Should().ContainSingle();
        handler.Requests[0].RequestUri!.PathAndQuery.Should().Be("/venues/aventura");
    }

    [Fact]
    public async Task GetShowBySourceItemIdAsync_CallsSourceEndpoint()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(BuildShow(sourceItemId: 3)));
        var sut = BuildClient(handler);

        var result = await sut.GetShowBySourceItemIdAsync(3);

        result.Should().NotBeNull();
        result!.SourceItemId.Should().Be(3);
        handler.Requests.Should().ContainSingle();
        handler.Requests[0].RequestUri!.PathAndQuery.Should().Be("/shows/source/3");
    }

    [Fact]
    public async Task GetUpcomingShowsAsync_CallsUpcomingEndpoint()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(new PagedResult<ShowResponse>(
            [],
            new PaginationInfo(1, 10, 0, 0)
        )));
        var sut = BuildClient(handler);

        await sut.GetUpcomingShowsAsync(new ShowsQueryParams());

        handler.Requests.Should().ContainSingle();
        handler.Requests[0].RequestUri!.PathAndQuery.Should().StartWith("/shows/upcoming?");
    }

    private static DatabaseApiClient BuildClient(HttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://database-api/") });

    private static HttpResponseMessage JsonResponse<T>(T value) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(value, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
                System.Text.Encoding.UTF8,
                "application/json"
            )
        };

    private static ShowResponse BuildShow(int sourceItemId) =>
        new(
            Guid.NewGuid(),
            sourceItemId,
            "Duda Brack",
            "Description",
            false,
            new DateTime(2026, 6, 1),
            null,
            null,
            ["Outros"],
            [new VenueResponse(Guid.NewGuid(), "Teatro", "Address")],
            null,
            0,
            new DateTime(2026, 1, 1)
        );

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
