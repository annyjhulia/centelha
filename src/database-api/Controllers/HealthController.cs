using DatabaseApi.Data;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Npgsql;

namespace DatabaseApi.Controllers;

/// <summary>
/// Smoke test endpoints to confirm that the Postgres and Mongo connections
/// are working. These endpoints are temporary — when the controllers
/// reais (CulturalEvents, Interactions, etc.) estiverem prontos, podem ser removidos.
/// </summary>
[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    private readonly NpgsqlDataSource _postgres;
    private readonly MongoContext _mongo;

    // DI injeta ambos automaticamente porque foram registrados no Program.cs.
    public HealthController(NpgsqlDataSource postgres, MongoContext mongo)
    {
        _postgres = postgres;
        _mongo = mongo;
    }

    /// <summary>
    /// Postgres ping using raw Npgsql: opens a pooled connection, sends "SELECT 1",
    /// reads the scalar result. This is the pattern that ALL repositories will follow.
    /// </summary>
    [HttpGet("postgres")]
    public async Task<IActionResult> CheckPostgres()
    {
        try
        {
            // await using = ensures Dispose (returning the connection to the pool)
            // happens even if an exception is thrown midway.
            await using var conn = await _postgres.OpenConnectionAsync();
            await using var cmd = new NpgsqlCommand("SELECT 1", conn);

            // ExecuteScalarAsync = returns the first value of the first row (boxed in object).
            // For queries that return multiple rows/columns, use ExecuteReaderAsync.
            var result = await cmd.ExecuteScalarAsync();

            return Ok(new { status = "ok", db = "postgres", probe = result });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { status = "fail", db = "postgres", error = ex.Message });
        }
    }

    /// <summary>Ping no Mongo — usa o comando nativo "ping" do Mongo.</summary>
    [HttpGet("mongo")]
    public async Task<IActionResult> CheckMongo()
    {
        try
        {
            // "ping" is the cheapest command to confirm connectivity with Mongo.
            var result = await _mongo.Database.RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1));

            return Ok(new { status = "ok", db = "mongo", ping = result.ToString() });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { status = "fail", db = "mongo", error = ex.Message });
        }
    }

}
