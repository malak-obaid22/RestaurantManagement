using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>Staff records (one-to-one with a user). Admin and Manager; only Admin deletes.</summary>
[Route("api/employees")]
[Authorize(Roles = AppRoles.Management)]
public class EmployeesController : ApiControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service) => _service = service;

    /// <summary>List with search, filters, sorting and paging (query string).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] EmployeeQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    /// <summary>Get one by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Create.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Employee created.");
    }

    /// <summary>Update.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Employee updated.");

    /// <summary>Delete.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Employee deleted.");
    }
}
