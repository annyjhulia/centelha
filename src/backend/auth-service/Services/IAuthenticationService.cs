using AuthService.Models;

namespace AuthService.Services;

public interface IAuthenticationService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request);
    Task<AuthResponse> CompleteExternalLoginAsync(ExternalCompleteRequest request);
    Task<AuthUser> ValidateTokenAsync(string accessToken);
    Task<UserProfile> GetProfileAsync(string accessToken);
    string BuildGoogleOAuthUrl(string redirectTo);
}