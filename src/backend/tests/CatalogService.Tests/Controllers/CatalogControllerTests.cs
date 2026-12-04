using CatalogService.Controllers;
using CatalogService.Models;
using CatalogService.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CatalogService.Tests.Controllers;

public class CatalogControllerTests
{
    private readonly Mock<ICatalogService> _serviceMock;
    private readonly CatalogController _sut;

    public CatalogControllerTests()
    {
        _serviceMock = new Mock<ICatalogService>();
        _sut = new CatalogController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetShows_ReturnsOkWithShowList()
    {
        var response = new ShowsListResponse(
        [
            new ShowSummary(Guid.NewGuid(), "Les Misérables", "Musical", 4.9, "A partir de R$ 80"),
        ], 1);

        _serviceMock.Setup(s => s.GetShowsAsync(null, null)).ReturnsAsync(response);

        var result = await _sut.GetShows(null, null);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ShowsListResponse>().Subject;
        body.Total.Should().Be(1);
    }

    [Fact]
    public async Task GetShows_WhenDatabaseApiFails_ReturnsBadGateway()
    {
        _serviceMock
            .Setup(s => s.GetShowsAsync(null, "Musical"))
            .ThrowsAsync(new HttpRequestException("downstream unavailable"));

        var result = await _sut.GetShows(null, "Musical");

        result.Result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status502BadGateway);
    }

    [Fact]
    public async Task GetUpcomingShows_ReturnsOkWithUpcomingShows()
    {
        var shows = new List<ShowSummary>
        {
            new ShowSummary(Guid.NewGuid(), "Lago dos Cisnes", "Dança", 4.9, "A partir de R$ 95"),
        };
        _serviceMock.Setup(s => s.GetUpcomingShowsAsync()).ReturnsAsync(shows);

        var result = await _sut.GetUpcomingShows();

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeAssignableTo<IEnumerable<ShowSummary>>().Subject;
        body.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetUpcomingShows_WhenDatabaseApiFails_ReturnsBadGateway()
    {
        _serviceMock
            .Setup(s => s.GetUpcomingShowsAsync())
            .ThrowsAsync(new HttpRequestException("downstream unavailable"));

        var result = await _sut.GetUpcomingShows();

        result.Result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status502BadGateway);
    }

    [Fact]
    public async Task GetShowById_WhenFound_ReturnsOk()
    {
        var id = Guid.NewGuid();
        var show = new ShowDetail(
            id, "Les Misérables", "Musical", "Um clássico",
            4.9, 500, new DateTime(2026, 6, 1), null,
            "Teatro Renault", "A partir de R$ 80");

        _serviceMock.Setup(s => s.GetShowByIdAsync(id)).ReturnsAsync(show);

        var result = await _sut.GetShowById(id);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ShowDetail>().Subject;
        body.Id.Should().Be(id);
    }

    [Fact]
    public async Task GetShowById_WhenNotFound_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.GetShowByIdAsync(id)).ReturnsAsync((ShowDetail?)null);

        var result = await _sut.GetShowById(id);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetShowById_WhenDatabaseApiFails_ReturnsBadGateway()
    {
        var id = Guid.NewGuid();
        _serviceMock
            .Setup(s => s.GetShowByIdAsync(id))
            .ThrowsAsync(new HttpRequestException("downstream unavailable"));

        var result = await _sut.GetShowById(id);

        result.Result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status502BadGateway);
    }
}
