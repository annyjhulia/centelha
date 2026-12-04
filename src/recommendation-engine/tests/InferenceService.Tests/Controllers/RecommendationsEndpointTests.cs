using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InferenceService.Models;
using InferenceService.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace InferenceService.Tests.Controllers;

public class RecommendationsEndpointTests : IClassFixture<RecommendationsEndpointTests.Factory>
{
    private readonly HttpClient _client;

    public RecommendationsEndpointTests(Factory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_WithUserIdValid_Returns200WithExpectedContract()
    {
        var response = await _client.GetAsync("/recommendations?userId=u_42&top=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<RecommendationsResponse>();
        payload.Should().NotBeNull();
        payload!.UserId.Should().Be("u_42");
        payload.Strategy.Should().BeOneOf("item-based", "popularity");
        payload.Count.Should().Be(payload.Items.Count);
        payload.Items.Should().OnlyContain(i => i.Rank >= 1 && !string.IsNullOrEmpty(i.ItemId));
    }

    [Fact]
    public async Task Get_RespectsTopParameter()
    {
        var response = await _client.GetAsync("/recommendations?userId=u_42&top=2");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<RecommendationsResponse>();
        payload!.Items.Should().HaveCountLessThanOrEqualTo(2);
    }

    [Fact]
    public async Task Get_WithoutUserId_Returns400()
    {
        var response = await _client.GetAsync("/recommendations");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_InvalidTop_Returns400()
    {
        var response = await _client.GetAsync("/recommendations?userId=u_42&top=0");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_NonexistentUserId_ReturnsPopularityFallback()
    {
        var response = await _client.GetAsync("/recommendations?userId=u_unknown&top=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<RecommendationsResponse>();
        payload!.Strategy.Should().Be("popularity");
    }

    public class Factory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Replaces the HTTP repository with an in-memory stub — tests
                // ficam isolados da Database API.
                services.RemoveAll<IRecommendationsRepository>();
                services.AddSingleton<IRecommendationsRepository, StubRepository>();
            });
        }
    }

    private class StubRepository : IRecommendationsRepository
    {
        private static readonly UserRecommendations U42 = new(
            "u_42", "item-based", "run_test",
            new List<RecommendationItem>
            {
                new("show_b", 0.9, 1),
                new("show_c", 0.8, 2),
                new("show_d", 0.7, 3)
            },
            DateTime.UtcNow);

        private static readonly UserRecommendations Popular = new(
            "__popular__", "popularity", "run_test",
            new List<RecommendationItem>
            {
                new("show_top1", 1000, 1),
                new("show_top2", 800, 2),
                new("show_top3", 600, 3)
            },
            DateTime.UtcNow);

        public Task<UserRecommendations?> GetByUserIdAsync(string userId, CancellationToken cancellationToken) =>
            Task.FromResult<UserRecommendations?>(userId == "u_42" ? U42 : null);

        public Task<UserRecommendations?> GetPopularAsync(CancellationToken cancellationToken) =>
            Task.FromResult<UserRecommendations?>(Popular);
    }
}
