using AuthService.Models;

namespace AuthService.Clients;

public interface ISupabaseAuthClient
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request);
    Task<AuthUser> GetUserAsync(string accessToken);
    Task<UserProfile> GetProfileAsync(string accessToken);
    string BuildGoogleOAuthUrl(string redirectTo);
}