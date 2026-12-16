using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>
/// Orders (many-to-many with menu items through order lines).
/// Flow: Pending -> Preparing -> Ready -> Served -> Paid (by a payment). Pending or Preparing can be Cancelled.
/// </summary>
[Route("api/orders")]
[Authorize(Roles = AppRoles.Staff)]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service) => _service = service;

    /// <summary>List with search (order number, customer, notes), filters, sorting and paging.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] OrderQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Create an order. Prices are taken from the menu; tax is added from appsettings (Restaurant:TaxRate).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.FrontOfHouse)]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Order created.");
    }

    /// <summary>Replace the items, table, customer or notes. Only while the order is Pending.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.FrontOfHouse)]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Order updated.");

    /// <summary>Move the order to its next status. The Chef can only set Preparing or Ready.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateStatusAsync(id, dto.Status, ct), $"Order status changed to {dto.Status}.");

    /// <summary>Delete a pending or cancelled order that has no payment.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Management)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Order deleted.");
    }
}
