using DatabaseApi.Data;
using DatabaseApi.Models.Dtos;
using Npgsql;

namespace DatabaseApi.Repositories;

public class VenueRepository(IDbConnectionFactory connectionFactory) : IVenueRepository
{
    public async Task<IReadOnlyList<VenueDto>> GetAventuraVenuesAsync()
    {
        const string sql = """
            SELECT id, name, address, COALESCE(aventura_venue, FALSE) AS aventura_venue
            FROM venues
            WHERE COALESCE(aventura_venue, FALSE) = TRUE
            ORDER BY name, id
            """;

        await using var connection = await connectionFactory.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var venues = new List<VenueDto>();
        while (await reader.ReadAsync())
        {
            venues.Add(new VenueDto(
                reader.GetGuid(reader.GetOrdinal("id")),
                reader.GetString(reader.GetOrdinal("name")),
                reader.GetString(reader.GetOrdinal("address")),
                reader.GetBoolean(reader.GetOrdinal("aventura_venue"))
            ));
        }

        return venues;
    }
}
