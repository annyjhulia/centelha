using System.Net;
using System.Net.Http.Json;
using DatabaseApi.Data;
using DatabaseApi.Models.Dtos;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace DatabaseApi.Tests.Integration;

public sealed class ShowsDatabaseIntegrationTests :
    IClassFixture<ShowsDatabaseIntegrationTests.DatabaseApiFixture>
{
    private readonly HttpClient _client;

    public ShowsDatabaseIntegrationTests(DatabaseApiFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task GetShows_WithGenreFilter_ReturnsCatalogFromPostgres()
    {
        var response = await _client.GetAsync("/shows?genre=Musical&page=1&pageSize=1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<PagedResult<ShowDto>>();
        payload.Should().NotBeNull();
        payload!.Pagination.Page.Should().Be(1);
        payload.Pagination.PageSize.Should().Be(1);
        payload.Pagination.TotalItems.Should().Be(2);
        payload.Pagination.TotalPages.Should().Be(2);
        payload.Data.Should().ContainSingle();

        var show = payload.Data.Single();
        show.SourceItemId.Should().Be(101);
        show.Title.Should().Be("Aventura Musical");
        show.Genres.Should().Contain("Musical");
        show.Venues.Should().ContainSingle(v =>
            v.Name == "Teatro Aventura" &&
            v.Address == "Rua do Teatro, 100" &&
            v.AventuraVenue);
    }

    [Fact]
    public async Task GetShowBySourceItemId_WhenMissing_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/shows/source/999999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAventuraVenues_ReturnsOnlyFlaggedVenues()
    {
        var response = await _client.GetAsync("/venues/aventura");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var venues = await response.Content.ReadFromJsonAsync<List<VenueDto>>();
        venues.Should().NotBeNull();
        venues.Should().ContainSingle(v =>
            v.Name == "Teatro Aventura" &&
            v.Address == "Rua do Teatro, 100" &&
            v.AventuraVenue);
        venues.Should().NotContain(v => v.Name == "Teatro Parceiro");
    }

    public sealed class DatabaseApiFixture : IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase("database_api_tests")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        private WebApplicationFactory<Program>? _factory;

        public HttpClient Client { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            await _postgres.StartAsync();
            await InitializeDatabaseAsync(_postgres.GetConnectionString());

            _factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseSetting("SUPABASE_DB_CONNECTION_STRING", _postgres.GetConnectionString());
                    builder.UseSetting("ConnectionStrings:Postgres", _postgres.GetConnectionString());
                    builder.UseSetting("MONGO_CONNECTION_STRING", "mongodb://localhost:1/database-api-tests");
                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll<IHostedService>();
                    });
                });

            Client = _factory.CreateClient();
        }

        public async Task DisposeAsync()
        {
            Client.Dispose();

            if (_factory is not null)
            {
                await _factory.DisposeAsync();
            }

            await _postgres.DisposeAsync();
        }

        private static async Task InitializeDatabaseAsync(string connectionString)
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            await ExecuteAsync(connection, SupabaseAuthSchemaStubSql);

            var schemaSql = await File.ReadAllTextAsync(
                Path.Combine(AppContext.BaseDirectory, "01_create_database.sql"));

            await ExecuteAsync(connection, schemaSql);
            await ExecuteAsync(connection, SeedSql);
        }

        private static async Task ExecuteAsync(NpgsqlConnection connection, string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        private const string SupabaseAuthSchemaStubSql = """
            CREATE SCHEMA IF NOT EXISTS auth;

            CREATE TABLE IF NOT EXISTS auth.users (
              id uuid PRIMARY KEY
            );
            """;

        private const string SeedSql = """
            INSERT INTO genres (id, name) VALUES
              ('11111111-1111-1111-1111-111111111111', 'Musical'),
              ('22222222-2222-2222-2222-222222222222', 'Drama');

            INSERT INTO venues (id, name, address, aventura_venue, created_at) VALUES
              ('33333333-3333-3333-3333-333333333333', 'Teatro Aventura', 'Rua do Teatro, 100', TRUE, '2026-01-01 00:00:00'),
              ('44444444-4444-4444-4444-444444444444', 'Teatro Parceiro', 'Rua Parceira, 200', FALSE, '2026-01-01 00:00:00');

            INSERT INTO cultural_events
              (id, source_item_id, title, description, aventura_production, start_date, end_date, purchase_link, created_at)
            VALUES
              ('55555555-5555-5555-5555-555555555555', 101, 'Aventura Musical', 'Espetaculo musical da Aventura.', TRUE, '2026-07-01 20:00:00', '2026-07-31 22:00:00', 'https://tickets.example.com/aventura-musical', '2026-01-01 00:00:00'),
              ('66666666-6666-6666-6666-666666666666', 102, 'Outro Musical', 'Outro espetaculo musical.', FALSE, '2026-08-01 20:00:00', NULL, 'https://tickets.example.com/outro-musical', '2026-01-01 00:00:00'),
              ('77777777-7777-7777-7777-777777777777', 103, 'Drama Intimista', 'Espetaculo dramatico.', FALSE, '2026-09-01 20:00:00', NULL, 'https://tickets.example.com/drama-intimista', '2026-01-01 00:00:00');

            INSERT INTO sessions (id, event_id, venue_id, session_date, notes) VALUES
              ('88888888-8888-8888-8888-888888888888', '55555555-5555-5555-5555-555555555555', '33333333-3333-3333-3333-333333333333', '2026-07-05 20:00:00', NULL),
              ('99999999-9999-9999-9999-999999999999', '66666666-6666-6666-6666-666666666666', '44444444-4444-4444-4444-444444444444', '2026-08-05 20:00:00', NULL),
              ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '77777777-7777-7777-7777-777777777777', '44444444-4444-4444-4444-444444444444', '2026-09-05 20:00:00', NULL);

            INSERT INTO event_tags (id, event_id, genre_id) VALUES
              ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '55555555-5555-5555-5555-555555555555', '11111111-1111-1111-1111-111111111111'),
              ('cccccccc-cccc-cccc-cccc-cccccccccccc', '66666666-6666-6666-6666-666666666666', '11111111-1111-1111-1111-111111111111'),
              ('dddddddd-dddd-dddd-dddd-dddddddddddd', '77777777-7777-7777-7777-777777777777', '22222222-2222-2222-2222-222222222222');
            """;
    }
}
