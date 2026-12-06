using OrderManagement.Domain.Entities;

namespace OrderManagement.UnitTests.Domain;

public class InventoryTests
{
    [Fact]
    public void HasEnoughStock_WhenQuantityIsAvailable_ShouldReturnTrue()
    {
        // Arrange
        var inventory = new Inventory(10, 10);

        // Act
        var result = inventory.HasEnoughStock(5);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void HasEnoughStock_WhenQuantityIsInsufficient_ShouldReturnFalse()
    {
        // Arrange
        var inventory = new Inventory(10, 5);

        // Act
        var result = inventory.HasEnoughStock(10);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Increase_WithPositiveQuantity_ShouldIncreaseStock()
    {
        // Arrange
        var inventory = new Inventory(10, 10);

        // Act
        inventory.Increase(5);

        // Assert
        Assert.Equal(15, inventory.Quantity);
    }
}
