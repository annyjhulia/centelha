using CatalogService.Clients;
using CatalogService.Models;
using FluentAssertions;
using Moq;
using Xunit;
using Sut = CatalogService.Services.CatalogService;

namespace CatalogService.Tests.Services;

public class CatalogServiceTests
{
    private readonly Mock<IDatabaseApiClient> _databaseApiClientMock;
    private readonly Sut _sut;

    public CatalogServiceTests()
    {
        _databaseApiClientMock = new Mock<IDatabaseApiClient>();
        _sut = new Sut(_databaseApiClientMock.Object);
    }

    [Fact]
    public async Task GetShowsAsync_DelegatesToDatabaseApiAndMapsLegacyContract()
    {
        ShowsQueryParams? captured = null;
        var id = Guid.NewGuid();
        _databaseApiClientMock
            .Setup(c => c.GetShowsAsync(It.IsAny<ShowsQueryParams>()))
            .Callback<ShowsQueryParams>(q => captured = q)
            .ReturnsAsync(new PagedResult<ShowResponse>(
                [
                    BuildShow(id, "A Noviça Rebelde", ["Espetáculo Musical"], 4.8, 312)
                ],
                new PaginationInfo(1, 100, 1, 1)
            ));

        var result = await _sut.GetShowsAsync("noviça", "Musical");

        captured.Should().NotBeNull();
        captured!.Title.Should().Be("noviça");
        captured.Genre.Should().Be("Musical");
        result.Total.Should().Be(1);
        result.Shows.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new ShowSummary(id, "A Noviça Rebelde", "Espetáculo Musical", 4.8, "Consulte a ticketeira")
        );
    }

    [Fact]
    public async Task GetUpcomingShowsAsync_DelegatesToDatabaseApiAndMapsLegacySummary()
    {
        var id = Guid.NewGuid();
        _databaseApiClientMock
            .Setup(c => c.GetUpcomingShowsAsync(It.IsAny<ShowsQueryParams>()))
            .ReturnsAsync(new PagedResult<ShowResponse>(
                [BuildShow(id, "Em Nome da Mãe", ["Espetáculo Teatral"], null, 0)],
                new PaginationInfo(1, 20, 1, 1)
            ));

        var result = (await _sut.GetUpcomingShowsAsync()).ToList();

        result.Should().ContainSingle();
        result[0].Id.Should().Be(id);
        result[0].Genre.Should().Be("Espetáculo Teatral");
        result[0].Rating.Should().Be(0);
        result[0].PriceFrom.Should().Be("Consulte a ticketeira");
    }

    [Fact]
    public async Task GetShowByIdAsync_WhenFound_MapsLegacyDetail()
    {
        var id = Guid.NewGuid();
        var venueId = Guid.NewGuid();
        _databaseApiClientMock
            .Setup(c => c.GetShowByIdAsync(id))
            .ReturnsAsync(new ShowDetailResponse(
                id,
                42,
                "Les Misérables",
                "Um clássico",
                false,
                new DateTime(2026, 6, 1),
                null,
                null,
                ["Espetáculo Musical"],
                [new VenueResponse(venueId, "Teatro Renault", "Av. Brigadeiro Luís Antônio")],
                [new SessionResponse(Guid.NewGuid(), venueId, "Teatro Renault", new DateTime(2026, 6, 2, 20, 0, 0), null)],
                4.9,
                500,
                new DateTime(2026, 1, 1)
            ));

        var result = await _sut.GetShowByIdAsync(id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Title.Should().Be("Les Misérables");
        result.Genre.Should().Be("Espetáculo Musical");
        result.Venue.Should().Be("Teatro Renault");
        result.PriceFrom.Should().Be("Consulte a ticketeira");
    }

    [Fact]
    public async Task GetShowByIdAsync_WhenNotFound_ReturnsNull()
    {
        var id = Guid.NewGuid();
        _databaseApiClientMock.Setup(c => c.GetShowByIdAsync(id)).ReturnsAsync((ShowDetailResponse?)null);

        var result = await _sut.GetShowByIdAsync(id);

        result.Should().BeNull();
    }

    private static ShowResponse BuildShow(
        Guid id,
        string title,
        IEnumerable<string> genres,
        double? ratingAverage,
        int ratingCount) =>
        new(
            id,
            1,
            title,
            "Description",
            false,
            new DateTime(2026, 6, 1),
            null,
            "https://tickets.example/show",
            genres,
            [new VenueResponse(Guid.NewGuid(), "Teatro", "Address")],
            ratingAverage,
            ratingCount,
            new DateTime(2026, 1, 1)
        );
}
