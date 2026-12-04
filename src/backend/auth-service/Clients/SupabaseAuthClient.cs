using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AuthService.Configurations;
using AuthService.Models;
using AuthService.Services;
using Microsoft.Extensions.Options;

namespace AuthService.Clients;

public sealed class SupabaseAuthClient : ISupabaseAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly SupabaseOptions _options;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public SupabaseAuthClient(
        HttpClient httpClient,
        IOptions<SupabaseOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var payload = new
        {
            email = request.Email,
            password = request.Password
        };

        var session = await SendSupabaseRequestAsync<SupabaseSessionResponse>(
            HttpMethod.Post,
            "/auth/v1/token?grant_type=password",
            payload
        );

        return MapSession(session);
    }

public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
{
    var payload = new
    {
        email = request.Email,
        password = request.Password,
        data = new
        {
            full_name = request.FullName,
            preferences = request.Preferences ?? Array.Empty<string>()
        }
    };

    using var document = await SendSupabaseRequestAsJsonDocumentAsync(
        HttpMethod.Post,
        "/auth/v1/signup",
        payload
    );

    return MapRegisterResponse(document.RootElement);
}

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request)
    {
        var payload = new
        {
            refresh_token = request.RefreshToken
        };

        var session = await SendSupabaseRequestAsync<SupabaseSessionResponse>(
            HttpMethod.Post,
            "/auth/v1/token?grant_type=refresh_token",
            payload
        );

        return MapSession(session);
    }

    public async Task<AuthUser> GetUserAsync(string accessToken)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_options.NormalizedUrl}/auth/v1/user"
        );

        request.Headers.Add("apikey", _options.AnonKey);
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            accessToken
        );

        var response = await _httpClient.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new SupabaseAuthException((int)response.StatusCode, body);
        }

        var user = JsonSerializer.Deserialize<SupabaseUser>(body, JsonOptions);

        if (user is null)
        {
            throw new SupabaseAuthException(
                500,
                "Invalid Supabase response when fetching the user."
            );
        }

        return MapUser(user);
    }

    public string BuildGoogleOAuthUrl(string redirectTo)
    {
        var encodedRedirectTo = Uri.EscapeDataString(redirectTo);

        return $"{_options.NormalizedUrl}/auth/v1/authorize" +
               $"?provider=google" +
               $"&redirect_to={encodedRedirectTo}";
    }

    private async Task<JsonDocument> SendSupabaseRequestAsJsonDocumentAsync(
    HttpMethod method,
    string path,
    object payload)
{
    var request = new HttpRequestMessage(
        method,
        $"{_options.NormalizedUrl}{path}"
    );

    request.Headers.Add("apikey", _options.AnonKey);

    var json = JsonSerializer.Serialize(payload);

    request.Content = new StringContent(
        json,
        Encoding.UTF8,
        "application/json"
    );

    var response = await _httpClient.SendAsync(request);
    var body = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        throw new SupabaseAuthException((int)response.StatusCode, body);
    }

    return JsonDocument.Parse(body);
}

private static AuthResponse MapRegisterResponse(JsonElement root)
{
    if (TryMapSessionFromJson(root, out var sessionResponse))
    {
        return sessionResponse;
    }

    if (
        root.TryGetProperty("user", out var userElement) &&
        userElement.ValueKind != JsonValueKind.Null
    )
    {
        var user = JsonSerializer.Deserialize<SupabaseUser>(
            userElement.GetRawText(),
            JsonOptions
        );

        if (user is not null)
        {
            return BuildEmailConfirmationResponse(user);
        }
    }

    if (root.TryGetProperty("id", out _))
    {
        var user = JsonSerializer.Deserialize<SupabaseUser>(
            root.GetRawText(),
            JsonOptions
        );

        if (user is not null)
        {
            return BuildEmailConfirmationResponse(user);
        }
    }

    throw new SupabaseAuthException(
        400,
        "Account created, but Supabase did not return an active session. Check email confirmation."
    );
}

private static bool TryMapSessionFromJson(
    JsonElement root,
    out AuthResponse authResponse)
{
    authResponse = default!;

    if (
        !root.TryGetProperty("access_token", out var accessTokenElement) ||
        !root.TryGetProperty("refresh_token", out var refreshTokenElement) ||
        !root.TryGetProperty("user", out var userElement)
    )
    {
        return false;
    }

    var accessToken = accessTokenElement.GetString();
    var refreshToken = refreshTokenElement.GetString();

    if (
        string.IsNullOrWhiteSpace(accessToken) ||
        string.IsNullOrWhiteSpace(refreshToken) ||
        userElement.ValueKind == JsonValueKind.Null
    )
    {
        return false;
    }

    var user = JsonSerializer.Deserialize<SupabaseUser>(
        userElement.GetRawText(),
        JsonOptions
    );

    if (user is null)
    {
        return false;
    }

    var expiresIn = 0;

    if (
        root.TryGetProperty("expires_in", out var expiresInElement) &&
        expiresInElement.ValueKind == JsonValueKind.Number
    )
    {
        expiresIn = expiresInElement.GetInt32();
    }

    authResponse = new AuthResponse(
        AccessToken: accessToken,
        RefreshToken: refreshToken,
        ExpiresIn: expiresIn,
        User: MapUser(user)
    );

    return true;
}

private static AuthResponse BuildEmailConfirmationResponse(SupabaseUser user)
{
    return new AuthResponse(
        AccessToken: null,
        RefreshToken: null,
        ExpiresIn: 0,
        User: MapUser(user),
        RequiresEmailConfirmation: true,
        Message: "Cadastro criado. Verifique seu e-mail para confirmar a conta antes de fazer login."
    );
}

    private async Task<T> SendSupabaseRequestAsync<T>(
        HttpMethod method,
        string path,
        object payload)
    {
        var request = new HttpRequestMessage(
            method,
            $"{_options.NormalizedUrl}{path}"
        );

        request.Headers.Add("apikey", _options.AnonKey);

        var json = JsonSerializer.Serialize(payload);

        request.Content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new SupabaseAuthException((int)response.StatusCode, body);
        }

        var result = JsonSerializer.Deserialize<T>(body, JsonOptions);

        if (result is null)
        {
            throw new SupabaseAuthException(
                500,
                "Invalid Supabase response."
            );
        }

        return result;
    }

    private static AuthResponse MapSession(SupabaseSessionResponse session)
    {
        if (
            string.IsNullOrWhiteSpace(session.AccessToken) ||
            string.IsNullOrWhiteSpace(session.RefreshToken) ||
            session.User is null
        )
        {
            throw new SupabaseAuthException(
                400,
                "Session not returned by Supabase. Check whether email confirmation is enabled."
            );
        }

        return new AuthResponse(
            AccessToken: session.AccessToken,
            RefreshToken: session.RefreshToken,
            ExpiresIn: session.ExpiresIn,
            User: MapUser(session.User)
        );
    }

    public async Task<UserProfile> GetProfileAsync(string accessToken)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_options.NormalizedUrl}/auth/v1/user"
        );

        request.Headers.Add("apikey", _options.AnonKey);
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            accessToken
        );

        var response = await _httpClient.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new SupabaseAuthException((int)response.StatusCode, body);
        }

        var user = JsonSerializer.Deserialize<SupabaseUser>(body, JsonOptions);

        if (user is null)
        {
            throw new SupabaseAuthException(
                500,
                "Invalid Supabase response when fetching the profile."
            );
        }

        return new UserProfile(
            Id: user.Id,
            Email: user.Email ?? string.Empty,
            Name: ExtractName(user.UserMetadata),
            Preferences: ExtractPreferences(user.UserMetadata)
        );
    }

    private static AuthUser MapUser(SupabaseUser user)
    {
        return new AuthUser(
            Id: user.Id,
            Email: user.Email ?? string.Empty,
            Name: ExtractName(user.UserMetadata)
        );
    }

    private static string? ExtractName(Dictionary<string, JsonElement>? metadata)
    {
        if (metadata is null)
        {
            return null;
        }

        if (
            metadata.TryGetValue("full_name", out var fullName) &&
            fullName.ValueKind == JsonValueKind.String
        )
        {
            return fullName.GetString();
        }

        if (
            metadata.TryGetValue("name", out var name) &&
            name.ValueKind == JsonValueKind.String
        )
        {
            return name.GetString();
        }

        return null;
    }

    private static string[] ExtractPreferences(Dictionary<string, JsonElement>? metadata)
    {
        if (metadata is null)
        {
            return [];
        }

        if (
            metadata.TryGetValue("preferences", out var prefs) &&
            prefs.ValueKind == JsonValueKind.Array
        )
        {
            return prefs.EnumerateArray()
                .Where(e => e.ValueKind == JsonValueKind.String)
                .Select(e => e.GetString()!)
                .ToArray();
        }

        return [];
    }
}