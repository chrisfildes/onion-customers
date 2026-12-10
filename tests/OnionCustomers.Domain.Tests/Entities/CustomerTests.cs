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

    [Fact]
    public void Update_WhenCalled_ChangesNameEmailAndUpdatedTime()
    {
        var customer = Customer.Create("Ada Lovelace", "ada@example.com", Now);
        var later = Now.AddDays(1);

        customer.Update("Ada King", "ada.king@example.com", later);

        Assert.Equal("Ada King", customer.Name);
        Assert.Equal("ada.king@example.com", customer.Email);
        Assert.Equal(Now, customer.CreatedAtUtc);
        Assert.Equal(later, customer.UpdatedAtUtc);
    }
}
