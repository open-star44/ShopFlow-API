using ShopFlow.Domain.Entities;
using ShopFlow.Domain.Enums;
using ShopFlow.Domain.Exceptions;

namespace ShopFlow.UnitTests;

public class ProductTests
{
    [Fact]
    public void Create_NormalizesSku_AndRoundsPrice()
    {
        var product = Product.Create("Mouse", " mouse-001 ", "Nice", 19.999m, 5);

        Assert.Equal("MOUSE-001", product.Sku);
        Assert.Equal(20.00m, product.Price);
        Assert.Equal(5, product.StockQuantity);
    }

    [Fact]
    public void AdjustStock_Throws_WhenInsufficient()
    {
        var product = Product.Create("Mouse", "MOUSE-001", "", 10m, 2);

        var ex = Assert.Throws<DomainException>(() => product.AdjustStock(-3));
        Assert.Contains("Insufficient stock", ex.Message);
    }
}

public class OrderTests
{
    [Fact]
    public void Create_DecrementsStock_AndComputesTotal()
    {
        var mouse = Product.Create("Mouse", "MOUSE-001", "", 10m, 5);
        var hub = Product.Create("Hub", "HUB-001", "", 20m, 5);

        var order = Order.Create(Guid.NewGuid(), [(mouse, 2), (hub, 1)]);

        Assert.Equal(40m, order.Total);
        Assert.Equal(3, mouse.StockQuantity);
        Assert.Equal(4, hub.StockQuantity);
        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public void Cancel_RestoresStock()
    {
        var mouse = Product.Create("Mouse", "MOUSE-001", "", 10m, 5);
        var order = Order.Create(Guid.NewGuid(), [(mouse, 2)]);

        order.Cancel([mouse]);

        Assert.Equal(5, mouse.StockQuantity);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }
}
