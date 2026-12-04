using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FluentAssertions;
using Moq;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;
using TrackingService.Models;
using TrackingService.Clients;

namespace TrackingService.Tests;

public class TrackingIntegrationTests : IAsyncLifetime
{
    private WireMockServer _wireMockServer = default!;
    private HttpClient _client = default!;
    private WebApplicationFactory<Program> _factory = default!;
    private Mock<IDatabaseApiClient> _mockDatabaseApi = default!;

    public Task InitializeAsync()
    {
        // 1. Sobe o WireMock e stuba o JWKS no caminho REAL (issuer = {url}/auth/v1)
        _wireMockServer = WireMockServer.Start();
        _wireMockServer
            .Given(Request.Create().WithPath("/auth/v1/.well-known/jwks.json").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{ \"keys\": [] }"));

        // 2. Aponta a app para o WireMock ANTES da factory subir.
        //    Program.cs reads Supabase:Url before Build(), so an env var is used (Supabase__Url).
        Environment.SetEnvironmentVariable("Supabase__Url", _wireMockServer.Urls[0]);

        // 3. Mock of the Database API (consumed dependency)
        _mockDatabaseApi = new Mock<IDatabaseApiClient>();

        // 4. Configura a factory
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IDatabaseApiClient>(_mockDatabaseApi.Object);
                services.AddAuthentication("TestAuth")
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestAuth", options => { });
            });

            builder.UseSetting("Tracking:PseudonymizationSecret",
                "a-fake-test-secret-with-sufficient-length-12345");
        });

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("TestAuth");

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Environment.SetEnvironmentVariable("Supabase__Url", null); 
        _wireMockServer.Stop();
        _wireMockServer.Dispose();
        _factory.Dispose();
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task TrackEvent_ShouldReturn202Accepted_WhenProcessedSuccessfully()
    {
        var requestPayload = new TrackingEventRequest
        {
            Type = "click",
            EventId = "lion-king-show",
            SessionId = "session-123",
            FromScreen = "home",
            ToScreen = "details"
        };

        _mockDatabaseApi
            .Setup(x => x.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var response = await _client.PostAsJsonAsync("/tracking/interactions", requestPayload);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
        _mockDatabaseApi.Verify(x => x.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task TrackEvent_ShouldReturnInternalServerError_WhenPersistenceFails()
    {
        var requestPayload = new TrackingEventRequest
        {
            Type = "view",
            EventId = "phantom-opera-show"
        };

        _mockDatabaseApi
            .Setup(x => x.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Database API unavailable"));

        var response = await _client.PostAsJsonAsync("/tracking/interactions", requestPayload);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }
}

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, 
        ILoggerFactory logger, UrlEncoder encoder) : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[] { new Claim("sub", "test-user-id-123") };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "TestAuth");
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}