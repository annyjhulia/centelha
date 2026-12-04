using CatalogService.Clients;
using CatalogService.Controllers;
using CatalogService.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CatalogService.Tests.Controllers;

public class ShowsControllerTests
{
    private readonly Mock<IDatabaseApiClient> _databaseApiClientMock = new();
    private readonly ShowsController _sut;

    public ShowsControllerTests()
    {
        _sut = new ShowsController(_databaseApiClientMock.Object);
    }

    [Fact]
    public async Task GetShows_ReturnsOkWithPagedList()
    {
        var response = new PagedResult<ShowResponse>(
            [BuildShow(Guid.NewGuid(), "A Noviça Rebelde")],
            new PaginationInfo(1, 10, 1, 1)
        );
        _databaseApiClientMock.Setup(c => c.GetShowsAsync(It.IsAny<ShowsQueryParams>())).ReturnsAsync(response);

        var result = await _sut.GetShows(new ShowsQueryParams { Genre = "Musical" });

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(response);
    }

    [Fact]
    public async Task GetShowById_WhenFound_ReturnsOk()
    {
        var id = Guid.NewGuid();
        var response = new ShowDetailResponse(
            id,
            42,
            "Les Misérables",
            "Description",
            false,
            new DateTime(2026, 6, 1),
            null,
            null,
            ["Espetáculo Musical"],
            [],
            [],
            4.9,
            12,
            new DateTime(2026, 1, 1)
        );
        _databaseApiClientMock.Setup(c => c.GetShowByIdAsync(id)).ReturnsAsync(response);

        var result = await _sut.GetShowById(id);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(response);
    }

    [Fact]
    public async Task GetShowById_WhenNotFound_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        _databaseApiClientMock.Setup(c => c.GetShowByIdAsync(id)).ReturnsAsync((ShowDetailResponse?)null);

        var result = await _sut.GetShowById(id);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetShowBySourceItemId_WhenFound_ReturnsOk()
    {
        var response = BuildShow(Guid.NewGuid(), "Duda Brack", sourceItemId: 3);
        _databaseApiClientMock.Setup(c => c.GetShowBySourceItemIdAsync(3)).ReturnsAsync(response);

        var result = await _sut.GetShowBySourceItemId(3);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(response);
    }

    [Fact]
    public async Task GetShowBySourceItemId_WhenNotFound_ReturnsNotFound()
    {
        _databaseApiClientMock.Setup(c => c.GetShowBySourceItemIdAsync(999)).ReturnsAsync((ShowResponse?)null);

        var result = await _sut.GetShowBySourceItemId(999);

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task GetUpcomingShows_ReturnsOkWithPagedList()
    {
        var response = new PagedResult<ShowResponse>(
            [BuildShow(Guid.NewGuid(), "Em Nome da Mãe")],
            new PaginationInfo(1, 10, 1, 1)
        );
        _databaseApiClientMock.Setup(c => c.GetUpcomingShowsAsync(It.IsAny<ShowsQueryParams>())).ReturnsAsync(response);

        var result = await _sut.GetUpcomingShows(new ShowsQueryParams());

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(response);
    }

    [Fact]
    public async Task GetShows_WhenDatabaseApiFails_ReturnsBadGateway()
    {
        _databaseApiClientMock
            .Setup(c => c.GetShowsAsync(It.IsAny<ShowsQueryParams>()))
            .ThrowsAsync(new HttpRequestException("downstream unavailable"));

        var result = await _sut.GetShows(new ShowsQueryParams());

        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status502BadGateway);
    }

    private static ShowResponse BuildShow(Guid id, string title, int sourceItemId = 1) =>
        new(
            id,
            sourceItemId,
            title,
            "Description",
            false,
            new DateTime(2026, 6, 1),
            null,
            null,
            ["Espetáculo Musical"],
            [],
            null,
            0,
            new DateTime(2026, 1, 1)
        );
}
