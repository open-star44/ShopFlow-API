using ShopFlow.Domain.Common;
using ShopFlow.Domain.Enums;
using ShopFlow.Domain.Exceptions;

namespace ShopFlow.Domain.Entities;

public sealed class Order : Entity
{
    private readonly List<OrderItem> _items = [];

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal Total => _items.Sum(i => i.LineTotal);

    private Order()
    {
    }

    public static Order Create(Guid customerId, IEnumerable<(Product Product, int Quantity)> lines)
    {
        if (customerId == Guid.Empty)
        {
            throw new DomainException("Customer id is required.");
        }

        var order = new Order { CustomerId = customerId };
        foreach (var (product, quantity) in lines)
        {
            if (!product.IsActive)
            {
                throw new DomainException($"Product '{product.Name}' is not available.");
            }

            product.AdjustStock(-quantity);
            order._items.Add(OrderItem.Create(product, quantity));
        }

        if (order._items.Count == 0)
        {
            throw new DomainException("Order must contain at least one item.");
        }

        return order;
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new DomainException("Only pending orders can be confirmed.");
        }

        Status = OrderStatus.Confirmed;
    }

    public void Cancel(IEnumerable<Product> products)
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new DomainException("Order is already cancelled.");
        }

        if (Status == OrderStatus.Confirmed)
        {
            throw new DomainException("Confirmed orders cannot be cancelled.");
        }

        var productMap = products.ToDictionary(p => p.Id);
        foreach (var item in _items)
        {
            if (productMap.TryGetValue(item.ProductId, out var product))
            {
                product.AdjustStock(item.Quantity);
            }
        }

        Status = OrderStatus.Cancelled;
    }
}
