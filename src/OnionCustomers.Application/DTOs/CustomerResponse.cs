namespace OnionCustomers.Application.DTOs;

public sealed record CustomerResponse(
    long CustomerId,
    string Name,
    string Email,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
