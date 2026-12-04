using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TrackingService.Controllers;
using TrackingService.Models;
using TrackingService.Services;
using Xunit;

namespace TrackingService.Tests.Controllers;

public class InteractionsControllerTests
{
    private readonly Mock<IInteractionService> _serviceMock = new();
    private readonly InteractionsController _sut;

    public InteractionsControllerTests()
    {
        _sut = new InteractionsController(_serviceMock.Object, NullLogger<InteractionsController>.Instance);
    }

    private void SetAuthenticatedUser(string subject)
    {
        var identity = new ClaimsIdentity([new Claim("sub", subject)], "TestAuth");
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    [Fact]
    public async Task Track_ValidEvent_Returns202AcceptedAndUsesJwtSub()
    {
        SetAuthenticatedUser("auth0|user-42");
        _serviceMock
            .Setup(s => s.RecordAsync("auth0|user-42", It.IsAny<TrackingEventRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(TrackingResult.Ok());

        var request = new TrackingEventRequest { Type = InteractionType.View, EventId = "show_rei_leao" };

        var result = await _sut.Track(request, CancellationToken.None);

        result.Should().BeOfType<AcceptedResult>();
        _serviceMock.Verify(
            s => s.RecordAsync("auth0|user-42", request, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Track_InvalidEvent_Returns400BadRequestWithMensagem()
    {
        SetAuthenticatedUser("auth0|user-42");
        _serviceMock
            .Setup(s => s.RecordAsync(It.IsAny<string>(), It.IsAny<TrackingEventRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(TrackingResult.Invalid("Field 'type' is required."));

        var result = await _sut.Track(new TrackingEventRequest(), CancellationToken.None);

        var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        bad.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task Track_WithoutSubClaim_Returns401Unauthorized()
    {
        // "Authenticated" user but without a "sub" claim — must not persist anything.
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([], "TestAuth"))
            }
        };

        var result = await _sut.Track(
            new TrackingEventRequest { Type = InteractionType.View, EventId = "show_rei_leao" },
            CancellationToken.None);

        result.Should().BeOfType<UnauthorizedObjectResult>();
        _serviceMock.Verify(
            s => s.RecordAsync(It.IsAny<string>(), It.IsAny<TrackingEventRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Track_UsesNameIdentifierClaimAsFallback()
    {
        // Se o handler do JWT mapeou "sub" para NameIdentifier (config legada), o controller
        // can still identify the user.
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "auth0|user-42")], "TestAuth");
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        _serviceMock
            .Setup(s => s.RecordAsync("auth0|user-42", It.IsAny<TrackingEventRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(TrackingResult.Ok());

        var result = await _sut.Track(
            new TrackingEventRequest { Type = InteractionType.View, EventId = "show_rei_leao" },
            CancellationToken.None);

        result.Should().BeOfType<AcceptedResult>();
    }
}
