using FluentAssertions;
using TrackingService.Models;
using TrackingService.Services;
using Xunit;

namespace TrackingService.Tests.Services;

public class InteractionValidatorTests
{
    [Fact]
    public void Validate_MissingType_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest { Type = null });
        error.Should().Contain("type");
    }

    [Fact]
    public void Validate_UnknownType_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest { Type = "scroll" });
        error.Should().Contain("scroll");
    }

    [Theory]
    [InlineData(InteractionType.View)]
    [InlineData(InteractionType.Click)]
    [InlineData(InteractionType.BuyLink)]
    public void Validate_ViewClickBuyLinkWithoutEventId_ReturnsError(string type)
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest { Type = type });
        error.Should().Contain("eventId");
    }

    [Theory]
    [InlineData(InteractionType.View)]
    [InlineData(InteractionType.Click)]
    [InlineData(InteractionType.BuyLink)]
    public void Validate_ViewClickBuyLinkWithEventId_ReturnsNull(string type)
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = type,
            EventId = "show_rei_leao"
        });
        error.Should().BeNull();
    }

    [Fact]
    public void Validate_DwellWithoutEventId_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Dwell,
            DurationMs = 1500
        });
        error.Should().Contain("eventId");
    }

    [Fact]
    public void Validate_DwellWithoutDurationMs_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Dwell,
            EventId = "show_rei_leao"
        });
        error.Should().Contain("durationMs");
    }

    [Fact]
    public void Validate_DwellWithZeroDuration_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Dwell,
            EventId = "show_rei_leao",
            DurationMs = 0
        });
        error.Should().Contain("durationMs");
    }

    [Fact]
    public void Validate_ValidDwell_ReturnsNull()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Dwell,
            EventId = "show_rei_leao",
            DurationMs = 2400
        });
        error.Should().BeNull();
    }

    [Fact]
    public void Validate_FavoriteWithoutValue_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Favorite,
            EventId = "show_rei_leao"
        });
        error.Should().Contain("value");
    }

    [Fact]
    public void Validate_ValidFavorite_ReturnsNull()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Favorite,
            EventId = "show_rei_leao",
            Value = true
        });
        error.Should().BeNull();
    }

    [Fact]
    public void Validate_SearchWithoutTerm_ReturnsError()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Search
        });
        error.Should().Contain("searchTerm");
    }

    [Fact]
    public void Validate_SearchWithTerm_ReturnsNull()
    {
        var error = InteractionValidator.Validate(new TrackingEventRequest
        {
            Type = InteractionType.Search,
            SearchTerm = "Rei Leão"
        });
        error.Should().BeNull();
    }
}
