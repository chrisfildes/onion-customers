using OnionCustomers.Domain.Common;

namespace OnionCustomers.Infrastructure.Time;

internal sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
