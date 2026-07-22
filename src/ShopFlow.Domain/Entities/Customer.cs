using ShopFlow.Domain.Common;

namespace ShopFlow.Domain.Entities;

public sealed class Customer : Entity
{
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private Customer()
    {
    }

    public static Customer Create(string email, string displayName, string passwordHash)
    {
        return new Customer
        {
            Email = email.Trim().ToLowerInvariant(),
            DisplayName = displayName.Trim(),
            PasswordHash = passwordHash
        };
    }
}
