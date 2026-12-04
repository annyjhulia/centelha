using System.Text.Json;
using DatabaseApi.Data;
using DatabaseApi.Models.Dtos;
using Npgsql;
using NpgsqlTypes;

namespace DatabaseApi.Repositories;

/// <summary>
/// Reads shows from Postgres using raw ADO.NET (no ORM).
/// </summary>
public class ShowRepository(IDbConnectionFactory connectionFactory) : IShowRepository
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // The filters are shared by regular listing and upcoming queries.
    // Each predicate short-circuits when its parameter is NULL, so callers
    // can pass any subset of filters.
    private const string FilterPredicates = @"
          (@title::text IS NULL OR LOWER(ce.title) LIKE '%' || LOWER(@title) || '%')
          AND (@genre::text IS NULL OR EXISTS (
              SELECT 1
              FROM event_tags et
              INNER JOIN genres g ON et.genre_id = g.id
              WHERE et.event_id = ce.id
                AND LOWER(g.name) LIKE '%' || LOWER(@genre) || '%'
          ))
          AND (@startDate::timestamp IS NULL OR ce.start_date >= @startDate)
          AND (@endDate::timestamp   IS NULL OR ce.end_date IS NULL OR ce.end_date <= @endDate)
          AND (@aventura::boolean    IS NULL OR ce.aventura_production = @aventura)
    ";

    private const string WhereClause = $"WHERE {FilterPredicates}";

    private const string ShowProjection = @"
                ce.id,
                ce.source_item_id,
                ce.title,
                ce.description,
                ce.aventura_production,
                ce.start_date,
                ce.end_date,
                ce.purchase_link,
                ce.created_at,
                (SELECT AVG(r.rating)::double precision
                 FROM reviews r
                 WHERE r.event_id = ce.id) AS rating_average,
                (SELECT COUNT(*)::int
                 FROM reviews r
                 WHERE r.event_id = ce.id) AS rating_count,
                COALESCE(
                    (SELECT jsonb_agg(DISTINCT g.name)
                     FROM event_tags et
                     INNER JOIN genres g ON et.genre_id = g.id
                     WHERE et.event_id = ce.id),
                    '[]'::jsonb
                )::text AS genres_json,
                COALESCE(
                    (SELECT jsonb_agg(v)
                     FROM (SELECT DISTINCT v.id, v.name, v.address, COALESCE(v.aventura_venue, FALSE) AS ""aventuraVenue""
                           FROM sessions s
                           INNER JOIN venues v ON s.venue_id = v.id
                           WHERE s.event_id = ce.id) v),
                    '[]'::jsonb
                )::text AS venues_json
    ";

    public async Task<PagedResult<ShowDto>> GetShowsAsync(ShowFilter filter)
    {
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var page = Math.Max(filter.Page, 1);
        var offset = (page - 1) * pageSize;

        var countSql = $"SELECT COUNT(*) FROM cultural_events ce {WhereClause}";

        var dataSql = $@"
            SELECT
                {ShowProjection}
            FROM cultural_events ce
            {WhereClause}
            ORDER BY ce.start_date, ce.id
            LIMIT @limit OFFSET @offset
        ";

        await using var connection = await connectionFactory.OpenAsync();

        long totalItems;
        await using (var countCmd = new NpgsqlCommand(countSql, connection))
        {
            AddFilterParameters(countCmd, filter);
            totalItems = (long)(await countCmd.ExecuteScalarAsync() ?? 0L);
        }

        var data = new List<ShowDto>();
        await using (var dataCmd = new NpgsqlCommand(dataSql, connection))
        {
            AddFilterParameters(dataCmd, filter);
            dataCmd.Parameters.Add(new NpgsqlParameter("limit", NpgsqlDbType.Integer) { Value = pageSize });
            dataCmd.Parameters.Add(new NpgsqlParameter("offset", NpgsqlDbType.Integer) { Value = offset });

            await using var reader = await dataCmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                data.Add(ReadShow(reader));
            }
        }

        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling((double)totalItems / pageSize);
        return new PagedResult<ShowDto>(
            data,
            new PaginationInfo(page, pageSize, (int)totalItems, totalPages)
        );
    }

    public async Task<ShowDto?> GetShowBySourceItemIdAsync(int sourceItemId)
    {
        var sql = $@"
            SELECT
                {ShowProjection}
            FROM cultural_events ce
            WHERE ce.source_item_id = @sourceItemId
            LIMIT 1
        ";

        await using var connection = await connectionFactory.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.Add(new NpgsqlParameter("sourceItemId", NpgsqlDbType.Integer) { Value = sourceItemId });

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadShow(reader) : null;
    }

    public async Task<ShowDetailDto?> GetShowByIdAsync(Guid id)
    {
        var sql = $@"
            SELECT
                {ShowProjection},
                COALESCE(
                    (SELECT jsonb_agg(sess ORDER BY (sess.""sessionDate""))
                     FROM (SELECT DISTINCT
                               s.id,
                               s.venue_id AS ""venueId"",
                               v.name AS ""venueName"",
                               s.session_date AS ""sessionDate"",
                               s.notes
                           FROM sessions s
                           INNER JOIN venues v ON s.venue_id = v.id
                           WHERE s.event_id = ce.id) sess),
                    '[]'::jsonb
                )::text AS sessions_json
            FROM cultural_events ce
            WHERE ce.id = @id
            LIMIT 1
        ";

        await using var connection = await connectionFactory.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        var show = ReadShow(reader);
        var sessionsJsonOrd = reader.GetOrdinal("sessions_json");
        var sessions = JsonSerializer.Deserialize<List<SessionDto>>(
            reader.GetString(sessionsJsonOrd), JsonOpts) ?? [];

        return new ShowDetailDto(
            show.Id,
            show.SourceItemId,
            show.Title,
            show.Description,
            show.AventuraProduction,
            show.StartDate,
            show.EndDate,
            show.PurchaseLink,
            show.Genres,
            show.Venues,
            sessions,
            show.RatingAverage,
            show.RatingCount,
            show.CreatedAt
        );
    }

    public async Task<PagedResult<ShowDto>> GetUpcomingShowsAsync(ShowFilter filter)
    {
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var page = Math.Max(filter.Page, 1);
        var offset = (page - 1) * pageSize;

        var baseSql = $@"
            FROM cultural_events ce
            INNER JOIN sessions s ON s.event_id = ce.id
            WHERE s.session_date >= CURRENT_TIMESTAMP::timestamp
              AND {FilterPredicates}
        ";

        var countSql = $"SELECT COUNT(*) FROM (SELECT ce.id {baseSql} GROUP BY ce.id) upcoming";

        var dataSql = $@"
            WITH upcoming AS (
                SELECT ce.id, MIN(s.session_date) AS next_session_date
                {baseSql}
                GROUP BY ce.id
            )
            SELECT
                {ShowProjection}
            FROM cultural_events ce
            INNER JOIN upcoming u ON u.id = ce.id
            ORDER BY u.next_session_date, ce.id
            LIMIT @limit OFFSET @offset
        ";

        await using var connection = await connectionFactory.OpenAsync();

        long totalItems;
        await using (var countCmd = new NpgsqlCommand(countSql, connection))
        {
            AddFilterParameters(countCmd, filter);
            totalItems = (long)(await countCmd.ExecuteScalarAsync() ?? 0L);
        }

        var data = new List<ShowDto>();
        await using (var dataCmd = new NpgsqlCommand(dataSql, connection))
        {
            AddFilterParameters(dataCmd, filter);
            dataCmd.Parameters.Add(new NpgsqlParameter("limit", NpgsqlDbType.Integer) { Value = pageSize });
            dataCmd.Parameters.Add(new NpgsqlParameter("offset", NpgsqlDbType.Integer) { Value = offset });

            await using var reader = await dataCmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                data.Add(ReadShow(reader));
            }
        }

        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling((double)totalItems / pageSize);
        return new PagedResult<ShowDto>(
            data,
            new PaginationInfo(page, pageSize, (int)totalItems, totalPages)
        );
    }

    private static ShowDto ReadShow(NpgsqlDataReader reader)
    {
        var idOrd          = reader.GetOrdinal("id");
        var sourceOrd      = reader.GetOrdinal("source_item_id");
        var titleOrd       = reader.GetOrdinal("title");
        var descOrd        = reader.GetOrdinal("description");
        var aventuraOrd    = reader.GetOrdinal("aventura_production");
        var startOrd       = reader.GetOrdinal("start_date");
        var endOrd         = reader.GetOrdinal("end_date");
        var purchaseOrd    = reader.GetOrdinal("purchase_link");
        var createdOrd     = reader.GetOrdinal("created_at");
        var ratingAvgOrd   = reader.GetOrdinal("rating_average");
        var ratingCountOrd = reader.GetOrdinal("rating_count");
        var genresJsonOrd  = reader.GetOrdinal("genres_json");
        var venuesJsonOrd  = reader.GetOrdinal("venues_json");

        var genres = JsonSerializer.Deserialize<List<string>>(reader.GetString(genresJsonOrd)) ?? [];
        var venues = JsonSerializer.Deserialize<List<VenueDto>>(reader.GetString(venuesJsonOrd), JsonOpts) ?? [];

        return new ShowDto(
            Id: reader.GetGuid(idOrd),
            SourceItemId: reader.GetInt32(sourceOrd),
            Title: reader.GetString(titleOrd),
            Description: reader.IsDBNull(descOrd) ? null : reader.GetString(descOrd),
            AventuraProduction: reader.GetBoolean(aventuraOrd),
            StartDate: reader.GetDateTime(startOrd),
            EndDate: reader.IsDBNull(endOrd) ? null : reader.GetDateTime(endOrd),
            PurchaseLink: reader.IsDBNull(purchaseOrd) ? null : reader.GetString(purchaseOrd),
            Genres: genres,
            Venues: venues,
            RatingAverage: reader.IsDBNull(ratingAvgOrd) ? null : reader.GetDouble(ratingAvgOrd),
            RatingCount: reader.GetInt32(ratingCountOrd),
            CreatedAt: reader.GetDateTime(createdOrd)
        );
    }

    private static void AddFilterParameters(NpgsqlCommand cmd, ShowFilter filter)
    {
        cmd.Parameters.Add(new NpgsqlParameter("title", NpgsqlDbType.Text)
        {
            Value = string.IsNullOrWhiteSpace(filter.Title) ? DBNull.Value : filter.Title
        });
        cmd.Parameters.Add(new NpgsqlParameter("genre", NpgsqlDbType.Text)
        {
            Value = string.IsNullOrWhiteSpace(filter.Genre) ? DBNull.Value : filter.Genre
        });
        cmd.Parameters.Add(new NpgsqlParameter("startDate", NpgsqlDbType.Timestamp)
        {
            Value = (object?)filter.StartDate ?? DBNull.Value
        });
        cmd.Parameters.Add(new NpgsqlParameter("endDate", NpgsqlDbType.Timestamp)
        {
            Value = (object?)filter.EndDate ?? DBNull.Value
        });
        cmd.Parameters.Add(new NpgsqlParameter("aventura", NpgsqlDbType.Boolean)
        {
            Value = (object?)filter.AventuraProduction ?? DBNull.Value
        });
    }
}
