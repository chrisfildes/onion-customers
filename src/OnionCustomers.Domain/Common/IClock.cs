namespace OnionCustomers.Domain.Common;

public interface IClock
{
    DateTime UtcNow { get; }
}
