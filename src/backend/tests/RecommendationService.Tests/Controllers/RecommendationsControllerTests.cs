using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RecommendationService.Controllers;
using RecommendationService.Models;
using RecommendationService.Services;
using Xunit;

namespace RecommendationService.Tests.Controllers;

public class RecommendationsControllerTests
{
    private readonly Mock<IRecommendationOrchestrator> _orchestrator = new();
    private readonly RecommendationsController _sut;

    public RecommendationsControllerTests()
    {
        _sut = new RecommendationsController(_orchestrator.Object);
    }

    [Fact]
    public async Task Get_WithoutUserId_ReturnsBadRequest()
    {
        var result = await _sut.Get(userId: null, top: 10, lat: null, lon: null, geoWeight: null);
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(51)]
    public async Task Get_TopOutOfRange_ReturnsBadRequest(int top)
    {
        var result = await _sut.Get(userId: "u_42", top: top, lat: null, lon: null, geoWeight: null);
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(-91, 0)]
    [InlineData(0, 181)]
    [InlineData(0, -181)]
    public async Task Get_CoordinatesOutOfRange_ReturnsBadRequest(double lat, double lon)
    {
        var result = await _sut.Get(userId: "u_42", top: 10, lat: lat, lon: lon, geoWeight: null);
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Get_ValidWithoutLocation_PassesNullUserLocationToOrchestrator()
    {
        _orchestrator
            .Setup(o => o.GetAsync("u_42", 10, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RecommendationsApiResponse("u_42", "item-based", 0, false, 0, []));

        var result = await _sut.Get(userId: "u_42", top: 10, lat: null, lon: null, geoWeight: null);

        result.Result.Should().BeOfType<OkObjectResult>();
        _orchestrator.Verify(
            o => o.GetAsync("u_42", 10, null, null, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Get_ValidWithLocation_PassesUserLocationToOrchestrator()
    {
        _orchestrator
            .Setup(o => o.GetAsync("u_42", 10, It.IsAny<Coordinates>(), 0.5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RecommendationsApiResponse("u_42", "item-based", 0, true, 0.5, []));

        var result = await _sut.Get(userId: "u_42", top: 10, lat: -23.5, lon: -46.6, geoWeight: 0.5);

        result.Result.Should().BeOfType<OkObjectResult>();
        _orchestrator.Verify(
            o => o.GetAsync("u_42", 10,
                It.Is<Coordinates>(c => c.Latitude == -23.5 && c.Longitude == -46.6),
                0.5, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Compare_WithoutLatLon_ReturnsBadRequest()
    {
        var result = await _sut.Compare(userId: "u_42", lat: null, lon: null, top: 10, geoWeight: null);
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Compare_Valid_CallsOrchestratorWithCoordinates()
    {
        _orchestrator
            .Setup(o => o.CompareAsync("u_42", 10, It.IsAny<Coordinates>(), 0.5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GeoComparisonResponse(
                "u_42", 0.5,
                new GeoComparisonSide("item-based", []),
                new GeoComparisonSide("item-based", []),
                new GeoComparisonStats(0, 0, 0, 0)));

        var result = await _sut.Compare(userId: "u_42", lat: -23.5, lon: -46.6, top: 10, geoWeight: 0.5);

        result.Result.Should().BeOfType<OkObjectResult>();
    }
}
