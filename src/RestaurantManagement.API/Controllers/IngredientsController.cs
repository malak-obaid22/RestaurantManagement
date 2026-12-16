using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers;

/// <summary>Kitchen stock. Admin, Manager and Chef; only management deletes. Use lowStockOnly=true for the reorder list.</summary>
[Route("api/ingredients")]
[Authorize(Roles = AppRoles.Kitchen)]
public class IngredientsController : ApiControllerBase
{
    private readonly IIngredientService _service;

    public IngredientsController(IIngredientService service) => _service = service;

    /// <summary>List with search, filters, sorting and paging (query string).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<IngredientDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] IngredientQuery query, CancellationToken ct) =>
        OkResponse(await _service.GetAllAsync(query, ct));

    /// <summary>Get one by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<IngredientDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        OkResponse(await _service.GetByIdAsync(id, ct));

    /// <summary>Create.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<IngredientDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateIngredientDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedResponse(nameof(GetById), created.Id, created, "Ingredient created.");
    }

    /// <summary>Update.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<IngredientDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateIngredientDto dto, CancellationToken ct) =>
        OkResponse(await _service.UpdateAsync(id, dto, ct), "Ingredient updated.");

    /// <summary>Delete.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Management)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return DeletedResponse("Ingredient deleted.");
    }
}
