using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Domain.Tests.Entities;

public class CustomerTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_WhenCalled_SetsNameEmailAndTimes()
    {
        var customer = Customer.Create("Ada Lovelace", "ada@example.com", Now);

        Assert.Equal("Ada Lovelace", customer.Name);
        Assert.Equal("ada@example.com", customer.Email);
        Assert.Equal(Now, customer.CreatedAtUtc);
        Assert.Equal(Now, customer.UpdatedAtUtc);
    }
}
