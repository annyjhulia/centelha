using FluentAssertions;
using Microsoft.Extensions.Options;
using TrackingService.Configurations;
using TrackingService.Services;
using Xunit;

namespace TrackingService.Tests.Services;

public class PseudonymizerTests
{
    private static Pseudonymizer Create(string secret = "test-secret-123") =>
        new(Options.Create(new TrackingOptions { PseudonymizationSecret = secret }));

    [Fact]
    public void Pseudonymize_SameSubject_AlwaysReturnsSamePseudoId()
    {
        // Determinism is a PREREQUISITE of the KNN: without it, events of the same user become
        // different pseudo-ids and the model cannot group interactions.
        var sut = Create();
        var id1 = sut.Pseudonymize("auth0|user-42");
        var id2 = sut.Pseudonymize("auth0|user-42");
        id1.Should().Be(id2);
    }

    [Fact]
    public void Pseudonymize_DifferentSubjects_ReturnsDifferentPseudoIds()
    {
        var sut = Create();
        var a = sut.Pseudonymize("auth0|user-42");
        var b = sut.Pseudonymize("auth0|user-43");
        a.Should().NotBe(b);
    }

    [Fact]
    public void Pseudonymize_ReturnsFormatWithUPrefixUnderscoreAnd16Hex()
    {
        var sut = Create();
        var id = sut.Pseudonymize("auth0|user-42");
        id.Should().MatchRegex("^u_[0-9a-f]{16}$");
    }

    [Fact]
    public void Pseudonymize_SegredosDiferentes_GeramMapeamentosDiferentes()
    {
        // Changing the secret invalidates the mapping — used in key rotation.
        var a = Create("secret-a").Pseudonymize("auth0|user-42");
        var b = Create("secret-b").Pseudonymize("auth0|user-42");
        a.Should().NotBe(b);
    }

    [Fact]
    public void Constructor_EmptySecret_ThrowsInvalidOperationException()
    {
        var act = () => new Pseudonymizer(Options.Create(new TrackingOptions { PseudonymizationSecret = "" }));
        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Pseudonymize_EmptySubject_ThrowsArgumentException(string? subject)
    {
        var sut = Create();
        var act = () => sut.Pseudonymize(subject!);
        act.Should().Throw<ArgumentException>();
    }
}
