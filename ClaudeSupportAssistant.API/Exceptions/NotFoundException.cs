namespace ClaudeSupportAssistant.API.Exceptions;

public sealed class NotFoundException(string resource, object key)
    : AppException($"{resource} z ID '{key}' ne obstaja.", StatusCodes.Status404NotFound, "Vir ne obstaja");
