using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Dtos;

public class PaymentDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal OrderTotal { get; set; }
    public decimal Amount { get; set; }
    public decimal ChangeDue { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }
    public string? Reference { get; set; }
    public int ReceivedByUserId { get; set; }
    public string ReceivedByName { get; set; } = string.Empty;
}

public class CreatePaymentDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    [Range(0.01, 999_999_999)]
    public decimal Amount { get; set; }

    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod Method { get; set; } = PaymentMethod.Cash;

    [StringLength(100)]
    public string? Reference { get; set; }
}

public class UpdatePaymentDto
{
    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod Method { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }
}

public class PaymentQuery : QueryParameters
{
    public PaymentMethod? Method { get; set; }
    public int? OrderId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
}
