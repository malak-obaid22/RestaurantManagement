namespace RestaurantManagement.Core.Exceptions;

/// <summary>Base class for expected errors. The global middleware turns StatusCode into the HTTP status.</summary>
public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode, IEnumerable<string>? errors = null) : base(message)
    {
        StatusCode = statusCode;
        Errors = errors?.ToList() ?? new List<string>();
    }

    public int StatusCode { get; }
    public List<string> Errors { get; }
}

public class NotFoundException : AppException
{
    public NotFoundException(string entity, object key)
        : base($"{entity} with id '{key}' was not found.", 404) { }
}

public class BadRequestException : AppException
{
    public BadRequestException(string message, IEnumerable<string>? errors = null) : base(message, 400, errors) { }
}

public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, 409) { }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Invalid credentials.") : base(message, 401) { }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You do not have permission to do this.") : base(message, 403) { }
}
