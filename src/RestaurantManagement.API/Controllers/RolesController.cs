using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>Roles for role-based authorization. The six built-in roles cannot be renamed or deleted. Admin only.</summary>
[Route("api/roles")]
[Authorize(Roles = AppRoles.Admin)]
public class RolesController : ApiControllerBase
{
    private readonly IRoleService _service;

    public RolesController(IRoleService service) => _service = service;

    /// <summary>List with search, filters, sorting and paging (query string).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<RoleDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] RoleQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    /// <summary>Get one by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<RoleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Create.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RoleDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateRoleDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Role created.");
    }

    /// <summary>Update.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<RoleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Role updated.");

    /// <summary>Delete.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Role deleted.");
    }
}
