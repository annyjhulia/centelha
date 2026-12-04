namespace AuthService.Models;

public sealed record LoginRequest(
    string Email,
    string Password
);

public sealed record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    string[]? Preferences
);

public sealed record RefreshTokenRequest(
    string RefreshToken
);

public sealed record ExternalCompleteRequest(
    string AccessToken,
    string RefreshToken
);

public sealed record OAuthStartResponse(
    string Url
);

public sealed record AuthUser(
    string Id,
    string Email,
    string? Name
);

public sealed record UserProfile(
    string Id,
    string Email,
    string? Name,
    string[] Preferences
);

public sealed record AuthResponse(
    string? AccessToken,
    string? RefreshToken,
    int ExpiresIn,
    AuthUser? User,
    bool RequiresEmailConfirmation = false,
    string? Message = null
);