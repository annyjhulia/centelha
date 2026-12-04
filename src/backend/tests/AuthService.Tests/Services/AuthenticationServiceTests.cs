using AuthService.Clients;
using AuthService.Models;
using AuthService.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace AuthService.Tests.Services;

public class AuthenticationServiceTests
{
    private readonly Mock<ISupabaseAuthClient> _supabaseClientMock;
    private readonly AuthenticationService _sut;

    public AuthenticationServiceTests()
    {
        _supabaseClientMock = new Mock<ISupabaseAuthClient>();
        _sut = new AuthenticationService(_supabaseClientMock.Object);
    }

    private static AuthUser BuildUser() =>
        new("user-123", "ana@example.com", "Ana Souza");

    private static AuthResponse BuildAuthResponse() =>
        new(
            AccessToken: "access-token",
            RefreshToken: "refresh-token",
            ExpiresIn: 3600,
            User: BuildUser()
        );

    // ============================ LoginAsync ============================

    [Fact]
    public async Task LoginAsync_WithValidCredentials_DelegatesToSupabaseClient()
    {
        var request = new LoginRequest("ana@example.com", "Password@123");
        var expected = BuildAuthResponse();
        _supabaseClientMock
            .Setup(c => c.LoginAsync(request))
            .ReturnsAsync(expected);

        var result = await _sut.LoginAsync(request);

        result.Should().BeSameAs(expected);
        _supabaseClientMock.Verify(c => c.LoginAsync(request), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task LoginAsync_WithEmptyOrBlankEmail_ThrowsArgumentException(string? email)
    {
        var request = new LoginRequest(email!, "Password@123");

        var act = async () => await _sut.LoginAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Email is required.");
        _supabaseClientMock.Verify(c => c.LoginAsync(It.IsAny<LoginRequest>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task LoginAsync_WithEmptyOrBlankPassword_ThrowsArgumentException(string? password)
    {
        var request = new LoginRequest("ana@example.com", password!);

        var act = async () => await _sut.LoginAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Password is required.");
        _supabaseClientMock.Verify(c => c.LoginAsync(It.IsAny<LoginRequest>()), Times.Never);
    }

    // ============================ RegisterAsync ============================

    [Fact]
    public async Task RegisterAsync_WithValidData_DelegatesToSupabaseClient()
    {
        var request = new RegisterRequest(
            "Ana Souza",
            "ana@example.com",
            "Password@123",
            new[] { "Musical", "Drama" }
        );
        var expected = BuildAuthResponse();
        _supabaseClientMock
            .Setup(c => c.RegisterAsync(request))
            .ReturnsAsync(expected);

        var result = await _sut.RegisterAsync(request);

        result.Should().BeSameAs(expected);
        _supabaseClientMock.Verify(c => c.RegisterAsync(request), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RegisterAsync_WithEmptyName_ThrowsArgumentException(string? fullName)
    {
        var request = new RegisterRequest(fullName!, "ana@example.com", "Password@123", null);

        var act = async () => await _sut.RegisterAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Full name is required.");
        _supabaseClientMock.Verify(c => c.RegisterAsync(It.IsAny<RegisterRequest>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WithEmptyEmail_ThrowsArgumentException()
    {
        var request = new RegisterRequest("Ana", "", "Password@123", null);

        var act = async () => await _sut.RegisterAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Email is required.");
    }

    [Fact]
    public async Task RegisterAsync_WithEmptyPassword_ThrowsArgumentException()
    {
        var request = new RegisterRequest("Ana", "ana@example.com", "", null);

        var act = async () => await _sut.RegisterAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Password is required.");
    }

    // ============================ RefreshAsync ============================

    [Fact]
    public async Task RefreshAsync_WithTokenValid_DelegatesToSupabaseClient()
    {
        var request = new RefreshTokenRequest("refresh-token-valido");
        var expected = BuildAuthResponse();
        _supabaseClientMock
            .Setup(c => c.RefreshAsync(request))
            .ReturnsAsync(expected);

        var result = await _sut.RefreshAsync(request);

        result.Should().BeSameAs(expected);
        _supabaseClientMock.Verify(c => c.RefreshAsync(request), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RefreshAsync_WithEmptyToken_ThrowsArgumentException(string? token)
    {
        var request = new RefreshTokenRequest(token!);

        var act = async () => await _sut.RefreshAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Refresh token is required.");
        _supabaseClientMock.Verify(c => c.RefreshAsync(It.IsAny<RefreshTokenRequest>()), Times.Never);
    }

    // ============================ CompleteExternalLoginAsync ============================

    [Fact]
    public async Task CompleteExternalLoginAsync_WithValidTokens_ReturnsAuthResponseWithUser()
    {
        var request = new ExternalCompleteRequest("acc-tok", "ref-tok");
        var user = BuildUser();
        _supabaseClientMock
            .Setup(c => c.GetUserAsync("acc-tok"))
            .ReturnsAsync(user);

        var result = await _sut.CompleteExternalLoginAsync(request);

        result.AccessToken.Should().Be("acc-tok");
        result.RefreshToken.Should().Be("ref-tok");
        result.ExpiresIn.Should().Be(0);
        result.User.Should().BeSameAs(user);
        _supabaseClientMock.Verify(c => c.GetUserAsync("acc-tok"), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CompleteExternalLoginAsync_WithEmptyAccessToken_ThrowsArgumentException(string? accessToken)
    {
        var request = new ExternalCompleteRequest(accessToken!, "ref-tok");

        var act = async () => await _sut.CompleteExternalLoginAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Access token is required.");
        _supabaseClientMock.Verify(c => c.GetUserAsync(It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CompleteExternalLoginAsync_WithEmptyRefreshToken_ThrowsArgumentException(string? refreshToken)
    {
        var request = new ExternalCompleteRequest("acc-tok", refreshToken!);

        var act = async () => await _sut.CompleteExternalLoginAsync(request);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Refresh token is required.");
        _supabaseClientMock.Verify(c => c.GetUserAsync(It.IsAny<string>()), Times.Never);
    }

    // ============================ ValidateTokenAsync ============================

    [Fact]
    public async Task ValidateTokenAsync_WithTokenValid_ReturnsClientUser()
    {
        var user = BuildUser();
        _supabaseClientMock
            .Setup(c => c.GetUserAsync("token-valido"))
            .ReturnsAsync(user);

        var result = await _sut.ValidateTokenAsync("token-valido");

        result.Should().BeSameAs(user);
        _supabaseClientMock.Verify(c => c.GetUserAsync("token-valido"), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ValidateTokenAsync_WithEmptyToken_ThrowsArgumentException(string? token)
    {
        var act = async () => await _sut.ValidateTokenAsync(token!);

        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("Access token is required.");
        _supabaseClientMock.Verify(c => c.GetUserAsync(It.IsAny<string>()), Times.Never);
    }

    // ============================ BuildGoogleOAuthUrl ============================

    [Fact]
    public void BuildGoogleOAuthUrl_WithRedirectValid_ReturnsClientUrl()
    {
        _supabaseClientMock
            .Setup(c => c.BuildGoogleOAuthUrl("aventura://auth/callback"))
            .Returns("https://supabase.co/auth/v1/authorize?provider=google");

        var result = _sut.BuildGoogleOAuthUrl("aventura://auth/callback");

        result.Should().Be("https://supabase.co/auth/v1/authorize?provider=google");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BuildGoogleOAuthUrl_WithEmptyRedirect_ThrowsArgumentException(string? redirectTo)
    {
        var act = () => _sut.BuildGoogleOAuthUrl(redirectTo!);

        act.Should()
            .Throw<ArgumentException>()
            .WithMessage("redirectTo is required.");
        _supabaseClientMock.Verify(c => c.BuildGoogleOAuthUrl(It.IsAny<string>()), Times.Never);
    }
}
