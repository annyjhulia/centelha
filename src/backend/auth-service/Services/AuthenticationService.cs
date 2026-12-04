using AuthService.Clients;
using AuthService.Models;

namespace AuthService.Services;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly ISupabaseAuthClient _supabaseAuthClient;

    public AuthenticationService(ISupabaseAuthClient supabaseAuthClient)
    {
        _supabaseAuthClient = supabaseAuthClient;
    }

    public Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        ValidateEmailAndPassword(request.Email, request.Password);

        return _supabaseAuthClient.LoginAsync(request);
    }

    public Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new ArgumentException("Full name is required.");
        }

        ValidateEmailAndPassword(request.Email, request.Password);

        return _supabaseAuthClient.RegisterAsync(request);
    }

    public Task<AuthResponse> RefreshAsync(RefreshTokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new ArgumentException("Refresh token is required.");
        }

        return _supabaseAuthClient.RefreshAsync(request);
    }

    public async Task<AuthResponse> CompleteExternalLoginAsync(
        ExternalCompleteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AccessToken))
        {
            throw new ArgumentException("Access token is required.");
        }

        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new ArgumentException("Refresh token is required.");
        }

        var user = await _supabaseAuthClient.GetUserAsync(request.AccessToken);

        return new AuthResponse(
            AccessToken: request.AccessToken,
            RefreshToken: request.RefreshToken,
            ExpiresIn: 0,
            User: user
        );
    }

    public Task<AuthUser> ValidateTokenAsync(string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new ArgumentException("Access token is required.");
        }

        return _supabaseAuthClient.GetUserAsync(accessToken);
    }

    public Task<UserProfile> GetProfileAsync(string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new ArgumentException("Access token is required.");
        }

        return _supabaseAuthClient.GetProfileAsync(accessToken);
    }

    public string BuildGoogleOAuthUrl(string redirectTo)
    {
        if (string.IsNullOrWhiteSpace(redirectTo))
        {
            throw new ArgumentException("redirectTo is required.");
        }

        return _supabaseAuthClient.BuildGoogleOAuthUrl(redirectTo);
    }

    private static void ValidateEmailAndPassword(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password is required.");
        }
    }
}