using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Yarp.ReverseProxy.Forwarder;
using Xunit;

namespace ApiGateway.Tests
{
    public class GatewayRoutingTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public GatewayRoutingTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        // 1. Validates the security block (Authentication Barrier)
        [Theory]
        [InlineData("GET", "/shows")]
        [InlineData("GET", "/catalog/shows")]
        [InlineData("GET", "/api/nearby?lat=-22&lng=-43")]
        [InlineData("GET", "/recommendations?userId=1")]
        [InlineData("POST", "/tracking/interactions")] // Endpoint corrigido para POST real
        [InlineData("GET", "/gateway/me")]
        public async Task ProtectedRoutes_WithoutToken_ShouldReturn401Unauthorized(string method, string url)
        {
            var client = _factory.CreateClient();
            var request = new HttpRequestMessage(new HttpMethod(method), url);
            
            var response = await client.SendAsync(request);
            
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // 2. Valida o Roteamento Real (DoD: Testes de roteamento executados com downstream fake)
        [Theory]
        [InlineData("GET", "/shows/10", "http://catalog-service:8080/shows/10")]
        [InlineData("GET", "/catalog/shows", "http://catalog-service:8080/catalog/shows")]
        [InlineData("GET", "/api/nearby?lat=-23&lng=-46", "http://catalog-service:8080/api/nearby?lat=-23&lng=-46")]
        [InlineData("GET", "/recommendations?userId=42", "http://recommendation-service:8080/recommendations?userId=42")]
        [InlineData("POST", "/tracking/interactions", "http://tracking-service:8080/tracking/interactions")]
        public async Task AuthenticatedRoutes_ShouldForwardToCorrectContainerCluster(string method, string url, string expectedTargetUrl)
        {
            string actualForwardedUrl = null;

            // Stub to intercept the YARP outbound request before it hits the external network
            var mockHandler = new DelegatingHandlerStub((request, cancellationToken) =>
            {
                actualForwardedUrl = request.RequestUri.ToString();
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            // Configura o ambiente de teste injetando o Stub de rede e contornando a chamada ao Supabase
            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Replaces the YARP connection factory with our fake interceptor
                    services.AddSingleton<IForwarderHttpClientFactory>(new TestForwarderHttpClientFactory(mockHandler));

                    // Creates a mocked authentication scheme to simulate a perfectly valid token
                    services.AddAuthentication("TestScheme")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestScheme", options => { });
                });
            }).CreateClient();

            var request = new HttpRequestMessage(new HttpMethod(method), url);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("TestScheme");
            
            if (method == "POST")
            {
                request.Content = new StringContent("{}", Encoding.UTF8, "application/json");
            }

            // Act
            var response = await client.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(expectedTargetUrl, actualForwardedUrl); // Prova real que o roteamento apontou para o container certo!
        }
    }

    // --- CLASSES AUXILIARES (STUBS) PARA ISOLAMENTO DOS TESTES ---

    public class DelegatingHandlerStub : DelegatingHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;
        public DelegatingHandlerStub(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        {
            _handler = handler;
        }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return _handler(request, cancellationToken);
        }
    }

    public class TestForwarderHttpClientFactory : IForwarderHttpClientFactory
    {
        private readonly HttpMessageHandler _handler;
        public TestForwarderHttpClientFactory(HttpMessageHandler handler) => _handler = handler;
        public HttpMessageInvoker CreateClient(ForwarderHttpClientContext context) => new HttpMessageInvoker(_handler);
    }

    public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "user-yudi") };
            var identity = new ClaimsIdentity(claims, "TestScheme");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "TestScheme");
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}