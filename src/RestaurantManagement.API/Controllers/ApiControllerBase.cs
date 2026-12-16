using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.API.Controllers;

/// <summary>Shared helpers so every controller returns the same { success, message, data, errors } shape.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
public abstract class ApiControllerBase : ControllerBase
{
    protected OkObjectResult OkResponse<T>(T data, string message = "Request completed successfully.") =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected CreatedAtActionResult CreatedResponse<T>(string actionName, int id, T data, string message) =>
        CreatedAtAction(actionName, new { id }, ApiResponse<T>.Ok(data, message));

    protected OkObjectResult DeletedResponse(string message) => Ok(ApiResponse.Ok(message));
}
