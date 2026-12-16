using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>Ingredient suppliers. Admin and Manager.</summary>
[Route("api/suppliers")]
[Authorize(Roles = AppRoles.Management)]
public class SuppliersController : ApiControllerBase
{
    private readonly ISupplierService _service;

    public SuppliersController(ISupplierService service) => _service = service;

    /// <summary>List with search, filters, sorting and paging (query string).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SupplierDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] SupplierQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    /// <summary>Get one by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SupplierDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Create.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SupplierDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateSupplierDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Supplier created.");
    }

    /// <summary>Update.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SupplierDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Supplier updated.");

    /// <summary>Delete.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Supplier deleted.");
    }
}
