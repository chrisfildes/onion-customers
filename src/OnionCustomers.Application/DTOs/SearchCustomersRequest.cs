namespace OnionCustomers.Application.DTOs;

// Term is optional: with no term, the search returns every customer, a page at a time
public sealed record SearchCustomersRequest(string? Term = null, int PageIndex = 0, int PageSize = 10);
