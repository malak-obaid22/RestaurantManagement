using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>Dining tables. All staff can read; Admin and Manager can change.</summary>
[Route("api/tables")]
[Authorize(Roles = AppRoles.Staff)]
public class DiningTablesController : ApiControllerBase
{
    private readonly IDiningTableService _service;

    public DiningTablesController(IDiningTableService service) => _service = service;

    /// <summary>List with search, filters, sorting and paging (query string).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<DiningTableDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] DiningTableQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    /// <summary>Get one by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<DiningTableDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Create.</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Management)]
    [ProducesResponseType(typeof(ApiResponse<DiningTableDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateDiningTableDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Table created.");
    }

    /// <summary>Update.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Management)]
    [ProducesResponseType(typeof(ApiResponse<DiningTableDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDiningTableDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Table updated.");

    /// <summary>Delete.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Management)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Table deleted.");
    }
}
