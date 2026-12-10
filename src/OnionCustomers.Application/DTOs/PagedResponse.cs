namespace OnionCustomers.Application.DTOs;

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int PageIndex,
    int PageSize,
    int TotalCount,
    int PageCount);
