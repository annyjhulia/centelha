namespace DatabaseApi.Models.Dtos;

public record PagedResult<T>(
    IEnumerable<T> Data,
    PaginationInfo Pagination
);

public record PaginationInfo(
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);
