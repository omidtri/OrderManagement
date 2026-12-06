using OrderManagement.Domain.Enums;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

public static class SeedData
{
    private static readonly DateTime CreatedAt =
        new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    //  Admin@12345
    private const string AdminPasswordHash =
        "AQAAAAIAAYagAAAAEAOWl4xEuLpljSGUrklAkyrpcC+QtZrhkQQnakbrJgC/CilVfUFA2Zzs3mOfoujerw==";

    //	User@12345
    private const string UserPasswordHash =
        "AQAAAAIAAYagAAAAEG1tJnwViytWkj0nvONHgs5fIAi/PCnA2+9JyTypWQnD4HUXHUP71ojN/Y+WHIuzUQ==";

    private static readonly string[] FirstNames =
    {
        "Ali", "Reza", "Mohammad", "Hossein", "Amir",
        "Mehdi", "Saeed", "Morteza", "Nima", "Arman"
    };

    private static readonly string[] LastNames =
    {
        "Ahmadi", "Mohammadi", "Hosseini", "Karimi", "Rezaei",
        "Moradi", "Jafari", "Ebrahimi", "Rahimi", "Kazemi"
    };

    private static readonly string[] ProductNames =
    {
        "Laptop", "Mobile Phone", "Tablet", "Monitor",
        "Keyboard", "Mouse", "Headphone", "Speaker",
        "Smart Watch", "Power Bank", "Charger", "Router",
        "External SSD", "Flash Memory", "Webcam", "Microphone",
        "Printer", "Gaming Console", "Graphics Card", "CPU"
    };

    public static object[] Customers =>
        Enumerable.Range(1, 50)
            .Select(index => (object)new
            {
                Id = index,
                FirstName = FirstNames[(index - 1) % FirstNames.Length],
                LastName = LastNames[(index - 1) % LastNames.Length],
                Email = $"customer{index}@ordermanagement.local",
                PhoneNumber = $"0912{index:0000000}",
                Role = index == 1
                    ? UserRole.Admin
                    : UserRole.User,
                PasswordHash = index == 1
                    ? AdminPasswordHash
                    : UserPasswordHash,
                CreatedAt,
                UpdatedAt = (DateTime?)null
            })
            .ToArray();

    public static object[] Products =>
        Enumerable.Range(1, 200)
            .Select(index =>
            {
                var name =
                    $"{ProductNames[(index - 1) % ProductNames.Length]} Model {index}";

                return (object)new
                {
                    Id = index,
                    Name = name,
                    Description = $"Sample description for {name}",
                    Price = 150000m + ((index - 1) * 12500m),
                    IsActive = true,
                    CreatedAt,
                    UpdatedAt = (DateTime?)null
                };
            })
            .ToArray();

    public static object[] Inventories =>
        Enumerable.Range(1, 200)
            .Select(index => (object)new
            {
                Id = index,
                ProductId = index,
                Quantity = 20 + ((index - 1) % 81),
                CreatedAt,
                UpdatedAt = (DateTime?)null
            })
            .ToArray();
}