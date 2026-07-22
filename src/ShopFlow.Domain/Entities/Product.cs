using ShopFlow.Domain.Common;
using ShopFlow.Domain.Exceptions;

namespace ShopFlow.Domain.Entities;

public sealed class Product : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private Product()
    {
    }

    public static Product Create(string name, string sku, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name is required.");
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("Product SKU is required.");
        }

        if (price < 0)
        {
            throw new DomainException("Product price cannot be negative.");
        }

        if (stockQuantity < 0)
        {
            throw new DomainException("Stock quantity cannot be negative.");
        }

        return new Product
        {
            Name = name.Trim(),
            Sku = sku.Trim().ToUpperInvariant(),
            Description = description?.Trim() ?? string.Empty,
            Price = decimal.Round(price, 2),
            StockQuantity = stockQuantity
        };
    }

    public void UpdateDetails(string name, string description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name is required.");
        }

        if (price < 0)
        {
            throw new DomainException("Product price cannot be negative.");
        }

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = decimal.Round(price, 2);
    }

    public void AdjustStock(int delta)
    {
        var next = StockQuantity + delta;
        if (next < 0)
        {
            throw new DomainException($"Insufficient stock for '{Name}'.");
        }

        StockQuantity = next;
    }

    public void Deactivate() => IsActive = false;
}
