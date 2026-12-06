using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Persistence.Context;

namespace OrderManagement.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        CancellationToken cancellationToken = default)
    {
        var strategy = context.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            context.ChangeTracker.Clear();

            await using var transaction =
                await context.Database.BeginTransactionAsync(cancellationToken);

            var hasCustomers = await context.Customers.AnyAsync(cancellationToken);
            var hasProducts = await context.Products.AnyAsync(cancellationToken);
            var hasInventories = await context.Inventories.AnyAsync(cancellationToken);

            if (hasCustomers || hasProducts || hasInventories)
            {
                if (hasCustomers && hasProducts && hasInventories)
                {
                    await transaction.CommitAsync(cancellationToken);
                    return;
                }

                throw new InvalidOperationException(
                    "Database contains partial seed data. Please check the existing records.");
            }

            var customers = CreateCustomers();
            var products = CreateProducts();

            var inventories = products
                .Select((product, index) =>
                    new Inventory(
                        product.Id,
                        quantity: 20 + (index % 81)))
                .ToList();

            await context.Customers.AddRangeAsync(
                customers,
                cancellationToken);

            await context.Products.AddRangeAsync(
                products,
                cancellationToken);

            await context.Inventories.AddRangeAsync(
                inventories,
                cancellationToken);
            SetCustomerPasswords(customers);

            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        });
    }

    private static List<Customer> CreateCustomers()
    {
        var firstNames = new[]
        {
        "Ali", "Reza", "Mohammad", "Hossein", "Amir",
        "Mehdi", "Saeed", "Morteza", "Nima", "Arman"
    };

        var lastNames = new[]
        {
        "Ahmadi", "Mohammadi", "Hosseini", "Karimi", "Rezaei",
        "Moradi", "Jafari", "Ebrahimi", "Rahimi", "Kazemi"
    };

        var customers = new List<Customer>();

        for (var i = 0; i < 50; i++)
        {
            var customer = new Customer(
                firstName: firstNames[i % firstNames.Length],
                lastName: lastNames[i % lastNames.Length],
                email: $"customer{i + 1}@ordermanagement.local",
                phoneNumber: $"0912{i + 1:0000000}",
                role: i == 0 ? UserRole.Admin : UserRole.User);

            customers.Add(customer);
        }

        return customers;
    }

    private static List<Product> CreateProducts()
    {
        var productNames = new[]
        {
        "Laptop", "Mobile Phone", "Tablet", "Monitor",
        "Keyboard", "Mouse", "Headphone", "Speaker",
        "Smart Watch", "Power Bank", "Charger", "Router",
        "External SSD", "Flash Memory", "Webcam", "Microphone",
        "Printer", "Gaming Console", "Graphics Card", "CPU"
    };

        var products = new List<Product>();

        for (var i = 0; i < 200; i++)
        {
            var name = $"{productNames[i % productNames.Length]} Model {i + 1}";
            var price = 150000m + (i * 12500m);

            var product = new Product(
                name: name,
                price: price,
                description: $"Sample description for {name}");

            products.Add(product);
        }

        return products;
    }

    private static void SetCustomerPasswords(
        IEnumerable<Customer> customers)
    {
        var passwordHasher = new PasswordHasher<Customer>();

        foreach (var customer in customers)
        {
            if (!string.IsNullOrWhiteSpace(customer.PasswordHash))
                continue;

            var password = customer.Role == UserRole.Admin
                ? "Admin@12345"
                : "User@12345";

            var passwordHash = passwordHasher.HashPassword(
                customer,
                password);

            customer.SetPasswordHash(passwordHash);
        }
    }
}
