using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        try
        {
            var result = await _authenticationService.LoginAsync(request);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (SupabaseAuthException exception)
        {
            return StatusCode(
                exception.StatusCode,
                new
                {
                    message = "Could not authenticate the user.",
                    details = exception.ResponseBody
                }
            );
        }
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        try
        {
            var result = await _authenticationService.RegisterAsync(request);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (SupabaseAuthException exception)
        {
            var message = exception.StatusCode == 429
                ? "Muitas tentativas de cadastro. Aguarde alguns minutos e tente novamente."
                : "Could not register the user.";

            return StatusCode(
                exception.StatusCode,
                new { message, details = exception.ResponseBody }
            );
        }
    }

    [HttpGet("google/start")]
    public ActionResult<OAuthStartResponse> StartGoogleLogin(
        [FromQuery] string redirectTo)
    {
        try
        {
            var url = _authenticationService.BuildGoogleOAuthUrl(redirectTo);
            return Ok(new OAuthStartResponse(url));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPost("external/complete")]
    public async Task<ActionResult<AuthResponse>> CompleteExternalLogin(
        ExternalCompleteRequest request)
    {
        try
        {
            var result = await _authenticationService
                .CompleteExternalLoginAsync(request);

            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (SupabaseAuthException exception)
        {
            return StatusCode(
                exception.StatusCode,
                new
                {
                    message = "Could not validate the external login.",
                    details = exception.ResponseBody
                }
            );
        }
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(
        RefreshTokenRequest request)
    {
        try
        {
            var result = await _authenticationService.RefreshAsync(request);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (SupabaseAuthException exception)
        {
            return StatusCode(
                exception.StatusCode,
                new
                {
                    message = "Could not refresh the session.",
                    details = exception.ResponseBody
                }
            );
        }
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfile>> Profile()
    {
        var accessToken = ExtractBearerToken();

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return Unauthorized(new { message = "Access token not provided." });
        }

        try
        {
            var profile = await _authenticationService.GetProfileAsync(accessToken);
            return Ok(profile);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (SupabaseAuthException exception)
        {
            return StatusCode(
                exception.StatusCode,
                new
                {
                    message = "Invalid or expired token.",
                    details = exception.ResponseBody
                }
            );
        }
    }

    [HttpGet("me")]
    public async Task<ActionResult<AuthUser>> Me()
    {
        var accessToken = ExtractBearerToken();

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return Unauthorized(new { message = "Access token not provided." });
        }

        try
        {
            var user = await _authenticationService.ValidateTokenAsync(accessToken);
            return Ok(user);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (SupabaseAuthException exception)
        {
            return StatusCode(
                exception.StatusCode,
                new
                {
                    message = "Invalid or expired token.",
                    details = exception.ResponseBody
                }
            );
        }
    }

    private string? ExtractBearerToken()
    {
        var authorizationHeader = Request.Headers.Authorization.ToString();

        if (string.IsNullOrWhiteSpace(authorizationHeader))
        {
            return null;
        }

        const string bearerPrefix = "Bearer ";

        if (!authorizationHeader.StartsWith(bearerPrefix))
        {
            return null;
        }

        return authorizationHeader[bearerPrefix.Length..].Trim();
    }
}