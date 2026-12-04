namespace DatabaseApi.Models.Dtos;

public record ShowFilter(
    string? Title = null,
    string? Genre = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    bool? AventuraProduction = null,
    int Page = 1,
    int PageSize = 10
);
