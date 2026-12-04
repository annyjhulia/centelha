using DatabaseApi.Cache;
using DatabaseApi.Controllers;
using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace DatabaseApi.Tests.Controllers;

public class ShowsControllerTests
{
    private readonly Mock<IShowRepository> _repositoryMock = new();
    private readonly ShowsController _sut;

    public ShowsControllerTests()
    {
        // Cache em memória real e isolado por teste: a primeira chamada é sempre MISS,
        // então o controller delega ao repositório e devolve o mesmo objeto.
        var cache = new CatalogCache(
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())),
            NullLogger<CatalogCache>.Instance);
        _sut = new ShowsController(_repositoryMock.Object, cache);
    }

    [Fact]
    public async Task GetShows_ReturnsPagedList()
    {
        var response = new PagedResult<ShowDto>(
            [BuildShow(Guid.NewGuid(), "A Novica Rebelde")],
            new PaginationInfo(1, 10, 1, 1)
        );
        _repositoryMock.Setup(r => r.GetShowsAsync(It.IsAny<ShowFilter>())).ReturnsAsync(response);

        var result = await _sut.GetShows(new ShowFilter(Genre: "Musical"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(response);
    }

    [Fact]
    public async Task GetShowBySourceItemId_WhenFound_ReturnsOk()
    {
        var show = BuildShow(Guid.Parse("9933aa70-46f3-531e-95f8-c98a43925495"), "Duda Brack", sourceItemId: 3);
        _repositoryMock.Setup(r => r.GetShowBySourceItemIdAsync(3)).ReturnsAsync(show);

        var result = await _sut.GetShowBySourceItemId(3);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(show);
    }

    [Fact]
    public async Task GetShowBySourceItemId_WhenMissing_ReturnsNotFound()
    {
        _repositoryMock.Setup(r => r.GetShowBySourceItemIdAsync(999_999)).ReturnsAsync((ShowDto?)null);

        var result = await _sut.GetShowBySourceItemId(999_999);

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public void GetShowBySourceItemId_RouteUsesIntegerConstraint()
    {
        var method = typeof(ShowsController).GetMethod(nameof(ShowsController.GetShowBySourceItemId));

        method.Should().NotBeNull();
        var attribute = method!.GetCustomAttributes(typeof(HttpGetAttribute), inherit: false)
            .Should()
            .ContainSingle()
            .Which as HttpGetAttribute;

        attribute!.Template.Should().Be("source/{sourceItemId:int}");
    }

    [Fact]
    public async Task GetShowById_WhenFound_ReturnsDetail()
    {
        var id = Guid.NewGuid();
        var detail = new ShowDetailDto(
            id,
            1,
            "Les Miserables",
            "Description",
            false,
            new DateTime(2026, 6, 1),
            null,
            null,
            ["Musical Show"],
            [],
            [],
            4.9,
            10,
            new DateTime(2026, 1, 1)
        );
        _repositoryMock.Setup(r => r.GetShowByIdAsync(id)).ReturnsAsync(detail);

        var result = await _sut.GetShowById(id);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(detail);
    }

    [Fact]
    public async Task GetShowById_WhenNotFound_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetShowByIdAsync(id)).ReturnsAsync((ShowDetailDto?)null);

        var result = await _sut.GetShowById(id);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetUpcomingShows_ReturnsEventsWithoutDuplicates()
    {
        var eventId = Guid.NewGuid();
        var response = new PagedResult<ShowDto>(
            [BuildShow(eventId, "Em Nome da Mae")],
            new PaginationInfo(1, 10, 1, 1)
        );
        _repositoryMock.Setup(r => r.GetUpcomingShowsAsync(It.IsAny<ShowFilter>())).ReturnsAsync(response);

        var result = await _sut.GetUpcomingShows(new ShowFilter(Page: 1, PageSize: 10));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<PagedResult<ShowDto>>().Subject;
        body.Data.Should().ContainSingle(s => s.Id == eventId);
    }

    [Fact]
    public async Task GetShows_OnSecondCall_ServesFromCache_RepositoryQueriedOnce()
    {
        var response = new PagedResult<ShowDto>(
            [BuildShow(Guid.NewGuid(), "Cacheado")],
            new PaginationInfo(1, 10, 1, 1)
        );
        _repositoryMock.Setup(r => r.GetShowsAsync(It.IsAny<ShowFilter>())).ReturnsAsync(response);
        var filter = new ShowFilter(Genre: "Musical");

        await _sut.GetShows(filter);
        await _sut.GetShows(filter);

        // Regra de negócio do cache (Sprint 5): a segunda leitura equivalente é HIT
        // e não chega ao Postgres — alívio do gargalo do teste de carga.
        _repositoryMock.Verify(r => r.GetShowsAsync(It.IsAny<ShowFilter>()), Times.Once);
    }

    [Fact]
    public async Task GetShowById_WhenNotFound_CachesNegatively_RepositoryQueriedOnce()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetShowByIdAsync(id)).ReturnsAsync((ShowDetailDto?)null);

        await _sut.GetShowById(id);
        await _sut.GetShowById(id);

        // O cache aplica "negative caching" de curta duração para 404: a 2ª leitura é HIT
        // na sentinela de nulo, evitando reconsultar o banco para IDs inexistentes sob carga.
        _repositoryMock.Verify(r => r.GetShowByIdAsync(id), Times.Once);
    }

    private static ShowDto BuildShow(Guid id, string title, int sourceItemId = 1) =>
        new(
            id,
            sourceItemId,
            title,
            "Description",
            false,
            new DateTime(2026, 6, 1),
            null,
            null,
            ["Musical Show"],
            [],
            null,
            0,
            new DateTime(2026, 1, 1)
        );
}
