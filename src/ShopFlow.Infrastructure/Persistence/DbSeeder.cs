using Microsoft.EntityFrameworkCore;
using ShopFlow.Application.Abstractions;
using ShopFlow.Domain.Entities;
using ShopFlow.Infrastructure.Persistence;

namespace ShopFlow.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(ShopFlowDbContext db, IPasswordHasher passwordHasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Customers.AnyAsync())
        {
            db.Customers.Add(Customer.Create(
                "demo@shopflow.dev",
                "Demo Customer",
                passwordHasher.Hash("Demo1234!")));
        }

        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                Product.Create("Wireless Mouse", "MOUSE-001", "Ergonomic wireless mouse", 29.99m, 100),
                Product.Create("Mechanical Keyboard", "KEY-001", "RGB mechanical keyboard", 89.50m, 40),
                Product.Create("USB-C Hub", "HUB-001", "7-in-1 USB-C hub", 49.00m, 75));
        }

        await db.SaveChangesAsync();
    }
}
