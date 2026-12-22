namespace ClaudeSupportAssistant.API.Exceptions;

/// <summary>Zahtevek je veljaven, vendar ni združljiv s trenutnim stanjem vira.</summary>
public sealed class ConflictException(string message)
    : AppException(message, StatusCodes.Status409Conflict, "Konflikt s trenutnim stanjem");
