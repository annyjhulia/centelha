using AuthService.Controllers;
using AuthService.Models;
using AuthService.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AuthService.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthenticationService> _authServiceMock;
    private readonly AuthController _sut;

    public AuthControllerTests()
    {
        _authServiceMock = new Mock<IAuthenticationService>();
        _sut = new AuthController(_authServiceMock.Object);
    }

    private static AuthResponse BuildAuthResponse() =>
        new(
            AccessToken: "access-token",
            RefreshToken: "refresh-token",
            ExpiresIn: 3600,
            User: new AuthUser("u-1", "ana@example.com", "Ana")
        );

    private void SetAuthorizationHeader(string? value)
    {
        var httpContext = new DefaultHttpContext();
        if (value is not null)
        {
            httpContext.Request.Headers.Authorization = value;
        }
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    // ============================ Login ============================

    [Fact]
    public async Task Login_WhenSuccess_ReturnsOkWithResponse()
    {
        var request = new LoginRequest("ana@example.com", "Password@123");
        var expected = BuildAuthResponse();
        _authServiceMock.Setup(s => s.LoginAsync(request)).ReturnsAsync(expected);

        var result = await _sut.Login(request);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public async Task Login_WhenArgumentException_ReturnsBadRequest()
    {
        var request = new LoginRequest("", "Password@123");
        _authServiceMock
            .Setup(s => s.LoginAsync(request))
            .ThrowsAsync(new ArgumentException("Email is required."));

        var result = await _sut.Login(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Login_WhenSupabaseAuthException_ReturnsExceptionStatusCode()
    {
        var request = new LoginRequest("ana@example.com", "Password@123");
        _authServiceMock
            .Setup(s => s.LoginAsync(request))
            .ThrowsAsync(new SupabaseAuthException(401, "{\"error\":\"invalid_grant\"}"));

        var result = await _sut.Login(request);

        var status = result.Result.Should().BeOfType<ObjectResult>().Subject;
        status.StatusCode.Should().Be(401);
    }

    // ============================ Register ============================

    [Fact]
    public async Task Register_WhenSuccess_ReturnsOkWithResponse()
    {
        var request = new RegisterRequest("Ana", "ana@example.com", "Password@123", null);
        var expected = BuildAuthResponse();
        _authServiceMock.Setup(s => s.RegisterAsync(request)).ReturnsAsync(expected);

        var result = await _sut.Register(request);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public async Task Register_WhenArgumentException_ReturnsBadRequest()
    {
        var request = new RegisterRequest("", "ana@example.com", "Password@123", null);
        _authServiceMock
            .Setup(s => s.RegisterAsync(request))
            .ThrowsAsync(new ArgumentException("Full name is required."));

        var result = await _sut.Register(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Register_WhenSupabaseAuthException_ReturnsExceptionStatusCode()
    {
        var request = new RegisterRequest("Ana", "ana@example.com", "Password@123", null);
        _authServiceMock
            .Setup(s => s.RegisterAsync(request))
            .ThrowsAsync(new SupabaseAuthException(422, "{\"error\":\"user_already_exists\"}"));

        var result = await _sut.Register(request);

        var status = result.Result.Should().BeOfType<ObjectResult>().Subject;
        status.StatusCode.Should().Be(422);
    }

    // ============================ StartGoogleLogin ============================

    [Fact]
    public void StartGoogleLogin_WhenSuccess_ReturnsOkWithUrl()
    {
        _authServiceMock
            .Setup(s => s.BuildGoogleOAuthUrl("aventura://auth/callback"))
            .Returns("https://supabase.co/auth/v1/authorize?provider=google");

        var result = _sut.StartGoogleLogin("aventura://auth/callback");

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<OAuthStartResponse>().Subject;
        response.Url.Should().Be("https://supabase.co/auth/v1/authorize?provider=google");
    }

    [Fact]
    public void StartGoogleLogin_WhenArgumentException_ReturnsBadRequest()
    {
        _authServiceMock
            .Setup(s => s.BuildGoogleOAuthUrl(""))
            .Throws(new ArgumentException("redirectTo is required."));

        var result = _sut.StartGoogleLogin("");

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ============================ CompleteExternalLogin ============================

    [Fact]
    public async Task CompleteExternalLogin_WhenSuccess_ReturnsOk()
    {
        var request = new ExternalCompleteRequest("acc", "ref");
        var expected = BuildAuthResponse();
        _authServiceMock
            .Setup(s => s.CompleteExternalLoginAsync(request))
            .ReturnsAsync(expected);

        var result = await _sut.CompleteExternalLogin(request);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public async Task CompleteExternalLogin_WhenArgumentException_ReturnsBadRequest()
    {
        var request = new ExternalCompleteRequest("", "ref");
        _authServiceMock
            .Setup(s => s.CompleteExternalLoginAsync(request))
            .ThrowsAsync(new ArgumentException("Access token is required."));

        var result = await _sut.CompleteExternalLogin(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CompleteExternalLogin_WhenSupabaseAuthException_ReturnsExceptionStatusCode()
    {
        var request = new ExternalCompleteRequest("acc", "ref");
        _authServiceMock
            .Setup(s => s.CompleteExternalLoginAsync(request))
            .ThrowsAsync(new SupabaseAuthException(500, "internal"));

        var result = await _sut.CompleteExternalLogin(request);

        var status = result.Result.Should().BeOfType<ObjectResult>().Subject;
        status.StatusCode.Should().Be(500);
    }

    // ============================ Refresh ============================

    [Fact]
    public async Task Refresh_WhenSuccess_ReturnsOk()
    {
        var request = new RefreshTokenRequest("ref-tok");
        var expected = BuildAuthResponse();
        _authServiceMock.Setup(s => s.RefreshAsync(request)).ReturnsAsync(expected);

        var result = await _sut.Refresh(request);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public async Task Refresh_WhenArgumentException_ReturnsBadRequest()
    {
        var request = new RefreshTokenRequest("");
        _authServiceMock
            .Setup(s => s.RefreshAsync(request))
            .ThrowsAsync(new ArgumentException("Refresh token is required."));

        var result = await _sut.Refresh(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Refresh_WhenSupabaseAuthException_ReturnsExceptionStatusCode()
    {
        var request = new RefreshTokenRequest("ref-tok");
        _authServiceMock
            .Setup(s => s.RefreshAsync(request))
            .ThrowsAsync(new SupabaseAuthException(401, "invalid_refresh"));

        var result = await _sut.Refresh(request);

        var status = result.Result.Should().BeOfType<ObjectResult>().Subject;
        status.StatusCode.Should().Be(401);
    }

    // ============================ Me ============================

    [Fact]
    public async Task Me_WithoutHeaderAuthorization_ReturnsUnauthorized()
    {
        SetAuthorizationHeader(null);

        var result = await _sut.Me();

        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Me_WithHeaderWithoutBearer_ReturnsUnauthorized()
    {
        SetAuthorizationHeader("Token abc");

        var result = await _sut.Me();

        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Me_WithBearerToken_ReturnsOkWithUser()
    {
        SetAuthorizationHeader("Bearer abc.def.ghi");
        var user = new AuthUser("u-1", "ana@example.com", "Ana");
        _authServiceMock
            .Setup(s => s.ValidateTokenAsync("abc.def.ghi"))
            .ReturnsAsync(user);

        var result = await _sut.Me();

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(user);
    }

    [Fact]
    public async Task Me_WhenSupabaseAuthException_ReturnsExceptionStatusCode()
    {
        SetAuthorizationHeader("Bearer expirado");
        _authServiceMock
            .Setup(s => s.ValidateTokenAsync("expirado"))
            .ThrowsAsync(new SupabaseAuthException(401, "expired"));

        var result = await _sut.Me();

        var status = result.Result.Should().BeOfType<ObjectResult>().Subject;
        status.StatusCode.Should().Be(401);
    }

    [Fact]
    public async Task Me_WhenArgumentException_ReturnsBadRequest()
    {
        SetAuthorizationHeader("Bearer invalido");
        _authServiceMock
            .Setup(s => s.ValidateTokenAsync("invalido"))
            .ThrowsAsync(new ArgumentException("Access token is required."));

        var result = await _sut.Me();

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }
}
