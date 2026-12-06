using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.UnitTests.Domain;

public class OrderTests
{
    private readonly int _customerId = 20;

    [Fact]
    public void Constructor_ShouldCreatePendingOrder()
    {
        // Act
        var order = new Order(_customerId);

        // Assert
        Assert.Equal(_customerId, order.CustomerId);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(0, order.TotalAmount);
        Assert.Empty(order.Items);
    }

    [Fact]
    public void AddItem_WithValidData_ShouldAddItem()
    {
        // Arrange
        var order = new Order(_customerId);
        var productId = 10;

        // Act
        var result = order.AddItem(
            productId,
            "Test Product",
            100,
            2);

        // Assert
        Assert.False(result.IsError);
        Assert.Single(order.Items);
        Assert.Equal(200, order.TotalAmount);
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ShouldReturnError()
    {
        // Arrange
        var order = new Order(_customerId);

        // Act
        var result = order.AddItem(
            10,
            "Test Product",
            100,
            0);

        // Assert
        Assert.True(result.IsError);
        Assert.Empty(order.Items);
    }

    [Fact]
    public void AddItem_WithNegativePrice_ShouldReturnError()
    {
        // Arrange
        var order = new Order(_customerId);

        // Act
        var result = order.AddItem(
            10,
            "Test Product",
            -100,
            1);

        // Assert
        Assert.True(result.IsError);
        Assert.Empty(order.Items);
    }

    [Fact]
    public void ChangeStatus_FromPendingToConfirmed_ShouldSucceed()
    {
        // Arrange
        var order = new Order(_customerId);

        // Act
        var result = order.ChangeStatus(OrderStatus.Confirmed);

        // Assert
        Assert.False(result.IsError);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void ChangeStatus_FromPendingToShipped_ShouldReturnError()
    {
        // Arrange
        var order = new Order(_customerId);

        // Act
        var result = order.ChangeStatus(OrderStatus.Shipped);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void ChangeStatus_FromConfirmedToShipped_ShouldSucceed()
    {
        // Arrange
        var order = new Order(_customerId);
        order.ChangeStatus(OrderStatus.Confirmed);

        // Act
        var result = order.ChangeStatus(OrderStatus.Shipped);

        // Assert
        Assert.False(result.IsError);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void ChangeStatus_FromShippedToDelivered_ShouldSucceed()
    {
        // Arrange
        var order = new Order(_customerId);
        order.ChangeStatus(OrderStatus.Confirmed);
        order.ChangeStatus(OrderStatus.Shipped);

        // Act
        var result = order.ChangeStatus(OrderStatus.Delivered);

        // Assert
        Assert.False(result.IsError);
        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void AddItem_AfterConfirmation_ShouldReturnError()
    {
        // Arrange
        var order = new Order(_customerId);
        order.ChangeStatus(OrderStatus.Confirmed);

        // Act
        var result = order.AddItem(
            10,
            "Test Product",
            100,
            1);

        // Assert
        Assert.True(result.IsError);
        Assert.Empty(order.Items);
    }
}