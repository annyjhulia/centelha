using System.Reflection;
using System.Security.Claims;
using ApiGateway.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ApiGateway.Tests.Controllers;

public class GatewayControllerTests
{
    private static GatewayController BuildSut(IEnumerable<Claim> claims)
    {
        var identity = new ClaimsIdentity(claims, authenticationType: "Bearer");
        var user = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = user };

        return new GatewayController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };
    }

    private static (string? id, string? email, string? role) ExtractAnonymousValues(object value)
    {
        var type = value.GetType();
        string? Read(string prop) => type.GetProperty(prop, BindingFlags.Instance | BindingFlags.Public)?.GetValue(value)?.ToString();
        return (Read("id"), Read("email"), Read("role"));
    }

    [Fact]
    public void GetMe_WithStandardSupabaseClaims_ReturnsIdEmailRole()
    {
        var sut = BuildSut(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-123"),
            new Claim(ClaimTypes.Email, "ana@example.com"),
            new Claim(ClaimTypes.Role, "authenticated")
        });

        var result = sut.GetMe();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var (id, email, role) = ExtractAnonymousValues(ok.Value!);

        id.Should().Be("user-123");
        email.Should().Be("ana@example.com");
        role.Should().Be("authenticated");
    }

    [Fact]
    public void GetMe_WithAlternativeSubEmailRoleClaims_ReturnsCorrectValues()
    {
        // Fallback path: the controller also accepts "sub" / "email" / "role" (standard Supabase JWT).
        var sut = BuildSut(new[]
        {
            new Claim("sub", "user-456"),
            new Claim("email", "bruno@example.com"),
            new Claim("role", "admin")
        });

        var result = sut.GetMe();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var (id, email, role) = ExtractAnonymousValues(ok.Value!);

        id.Should().Be("user-456");
        email.Should().Be("bruno@example.com");
        role.Should().Be("admin");
    }

    [Fact]
    public void GetMe_WithoutClaims_ReturnsNullFields()
    {
        var sut = BuildSut(Array.Empty<Claim>());

        var result = sut.GetMe();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var (id, email, role) = ExtractAnonymousValues(ok.Value!);

        id.Should().BeNull();
        email.Should().BeNull();
        role.Should().BeNull();
    }

    [Fact]
    public void GetMe_PrioritizaClaimNameIdentifierSobreSub()
    {
        var sut = BuildSut(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "primario"),
            new Claim("sub", "secundario")
        });

        var result = sut.GetMe();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var (id, _, _) = ExtractAnonymousValues(ok.Value!);

        id.Should().Be("primario");
    }
}
