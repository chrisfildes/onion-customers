namespace OnionCustomers.Domain.Common;

public static class DatabaseErrors
{
    public static readonly Error DuplicateKey =
        Error.Conflict("Database.DuplicateKey", "A row with the same unique value already exists");
}
