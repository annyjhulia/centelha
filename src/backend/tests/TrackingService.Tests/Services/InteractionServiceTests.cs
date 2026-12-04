using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TrackingService.Clients;
using TrackingService.Models;
using TrackingService.Services;
using Xunit;

namespace TrackingService.Tests.Services;

public class InteractionServiceTests
{
    private readonly Mock<IPseudonymizer> _pseudonymizer = new();
    private readonly Mock<IDatabaseApiClient> _databaseApi = new();
    private readonly InteractionService _sut;

    public InteractionServiceTests()
    {
        _pseudonymizer.Setup(p => p.Pseudonymize(It.IsAny<string>())).Returns("u_pseudo");
        _sut = new InteractionService(
            _pseudonymizer.Object,
            _databaseApi.Object,
            NullLogger<InteractionService>.Instance);
    }

    [Fact]
    public async Task RecordAsync_ValidEvent_PseudonymizesUserAndForwards()
    {
        var request = new TrackingEventRequest
        {
            Type = InteractionType.View,
            EventId = "show_rei_leao",
            SessionId = "sess_01"
        };

        InteractionDocument? captured = null;
        _databaseApi
            .Setup(c => c.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()))
            .Callback<InteractionDocument, CancellationToken>((doc, _) => captured = doc)
            .Returns(Task.CompletedTask);

        var result = await _sut.RecordAsync("auth0|user-42", request, CancellationToken.None);

        result.Success.Should().BeTrue();
        _pseudonymizer.Verify(p => p.Pseudonymize("auth0|user-42"), Times.Once);
        captured.Should().NotBeNull();
        captured!.UserId.Should().Be("u_pseudo");
        captured.Type.Should().Be(InteractionType.View);
        captured.EventId.Should().Be("show_rei_leao");
        captured.SessionId.Should().Be("sess_01");
        captured.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task RecordAsync_InvalidEvent_DoesNotForwardAndReturnsError()
    {
        var request = new TrackingEventRequest { Type = "scroll" };

        var result = await _sut.RecordAsync("auth0|user-42", request, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Error.Should().Contain("scroll");
        _databaseApi.Verify(
            c => c.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RecordAsync_ValidFavorite_PropagatesValueField()
    {
        var request = new TrackingEventRequest
        {
            Type = InteractionType.Favorite,
            EventId = "show_rei_leao",
            Value = true
        };

        InteractionDocument? captured = null;
        _databaseApi
            .Setup(c => c.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()))
            .Callback<InteractionDocument, CancellationToken>((doc, _) => captured = doc)
            .Returns(Task.CompletedTask);

        await _sut.RecordAsync("auth0|user-42", request, CancellationToken.None);

        captured!.Value.Should().BeTrue();
    }
}
