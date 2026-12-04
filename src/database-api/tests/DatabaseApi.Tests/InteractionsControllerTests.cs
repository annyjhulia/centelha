using DatabaseApi.Controllers;
using DatabaseApi.Models;
using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using System.Reflection;
using Xunit;

namespace DatabaseApi.Tests;

public class InteractionsControllerTests
{
    private readonly Mock<IInteractionRepository> _mockRepo;
    private readonly InteractionsController _sut;

    public InteractionsControllerTests()
    {
        _mockRepo = new Mock<IInteractionRepository>();
        _sut = new InteractionsController(_mockRepo.Object);
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201WithInteraction()
    {
        var request = new InteractionRequest { UserId = "u1", Type = "view", EventId = "e1" };
        _mockRepo.Setup(x => x.InsertAsync(It.IsAny<Interaction>())).Returns(Task.CompletedTask);

        var result = await _sut.Create(request);

        var created = result.Should().BeOfType<CreatedResult>().Subject;
        created.StatusCode.Should().Be(StatusCodes.Status201Created);
        created.Value.Should().BeOfType<Interaction>()
            .Which.Type.Should().Be("view");
    }

    [Theory]
    [InlineData("view",     "e1", null,  null)]
    [InlineData("click",    "e1", null,  null)]
    [InlineData("buyLink",  "e1", null,  null)]
    [InlineData("dwell",    "e1", 3000L, null)]
    [InlineData("search",   null, null,  "Musical")]
    public async Task Create_AllValidTypes_WithRequiredFields_Returns201(
        string type, string? eventId, long? durationMs, string? searchTerm)
    {
        var request = new InteractionRequest
        {
            UserId = "u1",
            Type = type,
            EventId = eventId,
            DurationMs = durationMs,
            SearchTerm = searchTerm
        };
        _mockRepo.Setup(x => x.InsertAsync(It.IsAny<Interaction>())).Returns(Task.CompletedTask);

        var result = await _sut.Create(request);

        result.Should().BeOfType<CreatedResult>();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Create_FavoriteWithValue_Returns201(bool value)
    {
        var request = new InteractionRequest
        {
            UserId = "u1",
            Type = "favorite",
            EventId = "e1",
            Value = value
        };
        _mockRepo.Setup(x => x.InsertAsync(It.IsAny<Interaction>())).Returns(Task.CompletedTask);

        var result = await _sut.Create(request);

        result.Should().BeOfType<CreatedResult>();
    }

    [Fact]
    public async Task Create_InvalidType_Returns400()
    {
        var request = new InteractionRequest { UserId = "u1", Type = "unknown_type" };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Fact]
    public async Task Create_MapsAllOptionalFields()
    {
        Interaction? captured = null;
        var request = new InteractionRequest
        {
            UserId = "u1",
            Type = "dwell",
            SessionId = "s1",
            EventId = "e1",
            DurationMs = 5000,
            FromScreen = "home",
            ToScreen = "detail",
            Value = true
        };

        _mockRepo
            .Setup(x => x.InsertAsync(It.IsAny<Interaction>()))
            .Callback<Interaction>(i => captured = i)
            .Returns(Task.CompletedTask);

        await _sut.Create(request);

        captured!.SessionId.Should().Be("s1");
        captured.EventId.Should().Be("e1");
        captured.DurationMs.Should().Be(5000);
        captured.FromScreen.Should().Be("home");
        captured.ToScreen.Should().Be("detail");
        captured.Value.Should().BeTrue();
    }

    [Fact]
    public async Task Create_PersistsExpectedTraceabilityFields()
    {
        Interaction? captured = null;
        var request = new InteractionRequest
        {
            UserId = "u_pseudo_123",
            Type = "view",
            SessionId = "sess_01",
            EventId = "show_01"
        };

        _mockRepo
            .Setup(x => x.InsertAsync(It.IsAny<Interaction>()))
            .Callback<Interaction>(i => captured = i)
            .Returns(Task.CompletedTask);

        await _sut.Create(request);

        captured.Should().NotBeNull();
        captured!.UserId.Should().Be("u_pseudo_123");
        captured.Type.Should().Be("view");
        captured.SessionId.Should().Be("sess_01");
        captured.EventId.Should().Be("show_01");
        captured.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
        captured.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void InteractionsController_DoesNotExposeMutationEndpoints()
    {
        var httpMethods = typeof(InteractionsController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .SelectMany(method => method.GetCustomAttributes<HttpMethodAttribute>())
            .SelectMany(attribute => attribute.HttpMethods)
            .ToList();

        httpMethods.Should().Contain("POST");
        httpMethods.Should().Contain("GET");
        httpMethods.Should().NotContain(["PUT", "PATCH", "DELETE"]);
    }

    [Theory]
    [InlineData("view")]
    [InlineData("click")]
    [InlineData("favorite")]
    [InlineData("buyLink")]
    public async Task Create_EventTypesWithoutEventId_Returns400(string type)
    {
        var request = new InteractionRequest { UserId = "u1", Type = type };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Fact]
    public async Task Create_DwellWithoutEventId_Returns400()
    {
        var request = new InteractionRequest { UserId = "u1", Type = "dwell", DurationMs = 3000 };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_EventTypesWithBlankEventId_Returns400(string eventId)
    {
        var request = new InteractionRequest { UserId = "u1", Type = "view", EventId = eventId };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Fact]
    public async Task Create_DwellWithoutDurationMs_Returns400()
    {
        var request = new InteractionRequest { UserId = "u1", Type = "dwell", EventId = "e1" };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-5000)]
    public async Task Create_DwellWithNonPositiveDurationMs_Returns400(long durationMs)
    {
        var request = new InteractionRequest { UserId = "u1", Type = "dwell", EventId = "e1", DurationMs = durationMs };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Fact]
    public async Task Create_SearchWithoutSearchTerm_Returns400()
    {
        var request = new InteractionRequest { UserId = "u1", Type = "search" };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Fact]
    public async Task Create_FavoriteWithoutValue_Returns400()
    {
        var request = new InteractionRequest { UserId = "u1", Type = "favorite", EventId = "e1" };

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mockRepo.Verify(x => x.InsertAsync(It.IsAny<Interaction>()), Times.Never);
    }

    [Fact]
    public async Task Export_InFilters_Returns200WithInteractions()
    {
        var interactions = new List<Interaction>
        {
            new() { UserId = "u1", Type = "view" }
        };
        _mockRepo.Setup(x => x.GetForExportAsync(null, 1000)).ReturnsAsync(interactions);

        var result = await _sut.Export(null, 1000);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(interactions);
    }

    [Fact]
    public async Task Export_WithSinceAndLimit_ForwardsToRepository()
    {
        var since = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        _mockRepo.Setup(x => x.GetForExportAsync(since, 500)).ReturnsAsync([]);

        await _sut.Export(since, 500);

        _mockRepo.Verify(x => x.GetForExportAsync(since, 500), Times.Once);
    }
}
