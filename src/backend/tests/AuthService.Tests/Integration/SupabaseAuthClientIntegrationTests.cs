using System.Net;
using AuthService.Clients;
using AuthService.Configurations;
using AuthService.Models;
using AuthService.Services;
using FluentAssertions;
using Microsoft.Extensions.Options;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace AuthService.Tests.Integration;

/// <summary>
/// Testes de integração do <see cref="SupabaseAuthClient"/> com a API externa de
/// autenticação do Supabase (#283). A API externa é simulada por um servidor WireMock
/// (stub HTTP), tornando os testes determinísticos e independentes de rede. Validam o
/// contrato HTTP real: caminho, header <c>apikey</c>/<c>Authorization</c>, e o mapeamento
/// das respostas de sucesso e de erro (4xx → <see cref="SupabaseAuthException"/>).
/// </summary>
public sealed class SupabaseAuthClientIntegrationTests : IDisposable
{
    private readonly WireMockServer _supabase = WireMockServer.Start();
    private readonly SupabaseAuthClient _sut;

    private const string AnonKey = "anon-key-de-teste";

    public SupabaseAuthClientIntegrationTests()
    {
        var options = Options.Create(new SupabaseOptions { Url = _supabase.Url!, AnonKey = AnonKey });
        _sut = new SupabaseAuthClient(new HttpClient(), options);
    }

    public void Dispose() => _supabase.Stop();

    private const string ValidSessionBody = """
    {
      "access_token": "jwt-access-123",
      "refresh_token": "jwt-refresh-456",
      "expires_in": 3600,
      "user": {
        "id": "11111111-1111-1111-1111-111111111111",
        "email": "ana@aventura.com",
        "user_metadata": { "full_name": "Ana Aventura" }
      }
    }
    """;

    private void StubJson(string method, string path, HttpStatusCode status, string body) =>
        _supabase
            .Given(Request.Create().WithPath(path).UsingMethod(method))
            .RespondWith(Response.Create()
                .WithStatusCode((int)status)
                .WithHeader("Content-Type", "application/json")
                .WithBody(body));

    // ---------------- LOGIN (positivo) ----------------

    [Fact]
    public async Task LoginAsync_WithValidCredentials_MapsSupabaseSession_AndSendsApiKey()
    {
        StubJson("POST", "/auth/v1/token", HttpStatusCode.OK, ValidSessionBody);

        var result = await _sut.LoginAsync(new LoginRequest("ana@aventura.com", "senha-correta"));

        result.AccessToken.Should().Be("jwt-access-123");
        result.RefreshToken.Should().Be("jwt-refresh-456");
        result.ExpiresIn.Should().Be(3600);
        result.User!.Id.Should().Be("11111111-1111-1111-1111-111111111111");
        result.User.Email.Should().Be("ana@aventura.com");
        result.User.Name.Should().Be("Ana Aventura");

        // Contrato com a API externa: o header apikey deve acompanhar a requisição.
        var request = _supabase.LogEntries.Should().ContainSingle().Subject.RequestMessage;
        request.Path.Should().Be("/auth/v1/token");
        request.Query.Should().ContainKey("grant_type")
            .WhoseValue.Should().Contain("password");
        request.Headers!["apikey"].Should().Contain(AnonKey);
    }

    // ---------------- LOGIN (negativo: credenciais inválidas) ----------------

    [Fact]
    public async Task LoginAsync_WhenSupabaseReturns400_ThrowsSupabaseAuthException()
    {
        StubJson("POST", "/auth/v1/token", HttpStatusCode.BadRequest,
            """{ "error": "invalid_grant", "error_description": "Invalid login credentials" }""");

        var act = async () => await _sut.LoginAsync(new LoginRequest("ana@aventura.com", "senha-errada"));

        var ex = (await act.Should().ThrowAsync<SupabaseAuthException>()).Which;
        ex.StatusCode.Should().Be(400);
        ex.ResponseBody.Should().Contain("Invalid login credentials");
    }

    // ---------------- REFRESH (positivo) ----------------

    [Fact]
    public async Task RefreshAsync_WithValidToken_MapsNewSession()
    {
        StubJson("POST", "/auth/v1/token", HttpStatusCode.OK, ValidSessionBody);

        var result = await _sut.RefreshAsync(new RefreshTokenRequest("jwt-refresh-456"));

        result.AccessToken.Should().Be("jwt-access-123");
        _supabase.LogEntries.Should().ContainSingle()
            .Which.RequestMessage.Query.Should().ContainKey("grant_type")
            .WhoseValue.Should().Contain("refresh_token");
    }

    // ---------------- GET USER (positivo: apikey + Bearer) ----------------

    [Fact]
    public async Task GetUserAsync_WithValidToken_SendsApiKeyAndBearer_AndMapsUser()
    {
        StubJson("GET", "/auth/v1/user", HttpStatusCode.OK, """
        {
          "id": "22222222-2222-2222-2222-222222222222",
          "email": "bruno@aventura.com",
          "user_metadata": { "full_name": "Bruno Teatro" }
        }
        """);

        var user = await _sut.GetUserAsync("jwt-access-123");

        user.Id.Should().Be("22222222-2222-2222-2222-222222222222");
        user.Email.Should().Be("bruno@aventura.com");
        user.Name.Should().Be("Bruno Teatro");

        var headers = _supabase.LogEntries.Should().ContainSingle().Subject.RequestMessage.Headers!;
        headers["apikey"].Should().Contain(AnonKey);
        headers["Authorization"].Should().Contain("Bearer jwt-access-123");
    }

    // ---------------- GET USER (negativo: token inválido) ----------------

    [Fact]
    public async Task GetUserAsync_WhenSupabaseReturns401_ThrowsSupabaseAuthException()
    {
        StubJson("GET", "/auth/v1/user", HttpStatusCode.Unauthorized,
            """{ "message": "invalid claim: missing sub claim" }""");

        var act = async () => await _sut.GetUserAsync("token-invalido");

        var ex = (await act.Should().ThrowAsync<SupabaseAuthException>()).Which;
        ex.StatusCode.Should().Be(401);
    }
}
