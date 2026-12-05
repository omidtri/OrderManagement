namespace OrderManagement.Domain.Entities;

public class Product : BaseEntity<int>
{
    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public bool IsActive { get; private set; }

    public Inventory Inventory { get; private set; } = null!;

    private Product()
    {
    }

    public Product(
        string name,
        decimal price,
        string? description = null)
    {
        Name = name;
        Price = price;
        Description = description;
        IsActive = true;
    }

    public void ChangePrice(decimal price)
    {
        Price = price;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdatedAt();
    }
}