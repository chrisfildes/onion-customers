using OnionCustomers.Domain.Common;

namespace OnionCustomers.Domain.Entities;

public sealed class Customer : Entity
{
    public const int NameMaxLength = 200;

    public const int EmailMaxLength = 320;

    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public static Customer Create(string name, string email, DateTime createdAtUtc) =>
        new()
        {
            Name = name,
            Email = email,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = createdAtUtc
        };

    public void Update(string name, string email, DateTime nowUtc)
    {
        Name = name;
        Email = email;
        UpdatedAtUtc = nowUtc;
    }
}
