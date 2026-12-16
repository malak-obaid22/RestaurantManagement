using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Dtos;

public class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public string? Notes { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public int? DiningTableId { get; set; }
    public int? TableNumber { get; set; }
    public int CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsPaid { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int Id { get; set; }
    public int MenuItemId { get; set; }
    public string MenuItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string? Notes { get; set; }
}

public class OrderLineDto
{
    [Range(1, int.MaxValue)]
    public int MenuItemId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }

    [StringLength(200)]
    public string? Notes { get; set; }
}

public class CreateOrderDto
{
    [EnumDataType(typeof(OrderType))]
    public OrderType Type { get; set; } = OrderType.DineIn;

    public int? CustomerId { get; set; }

    /// <summary>Required for dine-in orders.</summary>
    public int? DiningTableId { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    [MaxLength(50, ErrorMessage = "An order can have at most 50 lines.")]
    public List<OrderLineDto> Items { get; set; } = new();
}

/// <summary>Only allowed while the order is still Pending.</summary>
public class UpdateOrderDto : CreateOrderDto { }

public class UpdateOrderStatusDto
{
    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; set; }
}

public class OrderQuery : QueryParameters
{
    public OrderStatus? Status { get; set; }
    public OrderType? Type { get; set; }
    public int? CustomerId { get; set; }
    public int? DiningTableId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public decimal? MinTotal { get; set; }
    public decimal? MaxTotal { get; set; }
}
