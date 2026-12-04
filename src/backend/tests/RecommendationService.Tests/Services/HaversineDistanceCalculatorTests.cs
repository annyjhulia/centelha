using FluentAssertions;
using RecommendationService.Services;
using Xunit;

namespace RecommendationService.Tests.Services;

public class HaversineDistanceCalculatorTests
{
    private readonly HaversineDistanceCalculator _sut = new();

    [Fact]
    public void DistanceKm_PointToItself_ReturnsZero()
    {
        var p = new Coordinates(-23.5505, -46.6333);  // São Paulo
        _sut.DistanceKm(p, p).Should().BeApproximately(0, 1e-6);
    }

    [Fact]
    public void DistanceKm_SimétricaEntreOsDoisSentidos()
    {
        var a = new Coordinates(-23.5505, -46.6333);  // SP
        var b = new Coordinates(-22.9068, -43.1729);  // RJ
        _sut.DistanceKm(a, b).Should().BeApproximately(_sut.DistanceKm(b, a), 1e-9);
    }

    [Fact]
    public void DistanceKm_SaoPauloToRioDeJaneiro_AproximadamenteCorreto()
    {
        // Real distance ≈ 360 km (great-circle).
        var sp = new Coordinates(-23.5505, -46.6333);
        var rj = new Coordinates(-22.9068, -43.1729);
        _sut.DistanceKm(sp, rj).Should().BeInRange(355, 365);
    }

    [Fact]
    public void DistanceKm_PontosInMesmoEixoEquatorial_ProporcionalToArcoLongitude()
    {
        // 1° de longitude no equador ≈ 111.32 km
        var a = new Coordinates(0, 0);
        var b = new Coordinates(0, 1);
        _sut.DistanceKm(a, b).Should().BeApproximately(111.32, 0.5);
    }

    [Fact]
    public void DistanceKm_AntipodasNuncaUltrapassaMetadeOfPerimetro()
    {
        // Antipode → ~20015 km (perimeter/2). Verifies the algorithm does not overflow due to rounding.
        var a = new Coordinates(0, 0);
        var b = new Coordinates(0, 180);
        var d = _sut.DistanceKm(a, b);
        d.Should().BeInRange(20000, 20100);
    }
}
