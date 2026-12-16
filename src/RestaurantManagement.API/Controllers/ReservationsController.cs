using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>Table reservations. Staff manage all of them; a logged-in Customer sees and books only their own.</summary>
[Route("api/reservations")]
[Authorize]
public class ReservationsController : ApiControllerBase
{
    private const string ReadRoles = AppRoles.Staff + "," + AppRoles.Customer;
    private const string BookRoles = AppRoles.FrontOfHouse + "," + AppRoles.Customer;

    private readonly IReservationService _service;

    public ReservationsController(IReservationService service) => _service = service;

    /// <summary>List with search, filters (status, customerId, diningTableId, from, to), sorting and paging.</summary>
    [HttpGet]
    [Authorize(Roles = ReadRoles)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ReservationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] ReservationQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    [HttpGet("{id:int}")]
    [Authorize(Roles = ReadRoles)]
    [ProducesResponseType(typeof(ApiResponse<ReservationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Book a table. Checks seats, out-of-service tables and overlapping bookings.</summary>
    [HttpPost]
    [Authorize(Roles = BookRoles)]
    [ProducesResponseType(typeof(ApiResponse<ReservationDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateReservationDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Reservation created.");
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = BookRoles)]
    [ProducesResponseType(typeof(ApiResponse<ReservationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateReservationDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Reservation updated.");

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Management)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Reservation deleted.");
    }
}
