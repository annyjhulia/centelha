using System.Net.Http.Json;
using System.Web;
using CatalogService.Models;

namespace CatalogService.Clients;

public class DatabaseApiClient(HttpClient httpClient) : IDatabaseApiClient
{
    public async Task<PagedResult<ShowResponse>> GetShowsAsync(ShowsQueryParams query)
    {
        var qs = BuildQueryString(query);

        var response = await httpClient.GetAsync($"shows?{qs}");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PagedResult<ShowResponse>>();
        return result!;
    }

    public async Task<IReadOnlyCollection<VenueResponse>> GetAventuraVenuesAsync()
    {
        var response = await httpClient.GetAsync("venues/aventura");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<List<VenueResponse>>();
        return result ?? [];
    }

    public async Task<ShowDetailResponse?> GetShowByIdAsync(Guid id)
    {
        var response = await httpClient.GetAsync($"shows/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ShowDetailResponse>();
    }

    public async Task<ShowResponse?> GetShowBySourceItemIdAsync(int sourceItemId)
    {
        var response = await httpClient.GetAsync($"shows/source/{sourceItemId}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ShowResponse>();
    }

    public async Task<PagedResult<ShowResponse>> GetUpcomingShowsAsync(ShowsQueryParams query)
    {
        var qs = BuildQueryString(query);

        var response = await httpClient.GetAsync($"shows/upcoming?{qs}");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PagedResult<ShowResponse>>();
        return result!;
    }

    private static string BuildQueryString(ShowsQueryParams query)
    {
        var qs = HttpUtility.ParseQueryString(string.Empty);

        if (!string.IsNullOrWhiteSpace(query.Title)) qs["title"] = query.Title;
        if (!string.IsNullOrWhiteSpace(query.Genre)) qs["genre"] = query.Genre;
        if (query.StartDate.HasValue) qs["startDate"] = query.StartDate.Value.ToString("o");
        if (query.EndDate.HasValue) qs["endDate"] = query.EndDate.Value.ToString("o");
        if (query.AventuraProduction.HasValue) qs["aventuraProduction"] = query.AventuraProduction.Value.ToString().ToLower();
        qs["page"] = query.Page.ToString();
        qs["pageSize"] = query.PageSize.ToString();

        return qs.ToString() ?? string.Empty;
    }
}
