namespace ClaudeSupportAssistant.API.Exceptions;

/// <summary>
/// Osnova za pričakovane napake. Sporočilo se vrne klientu, zato ne sme vsebovati internih podrobnosti.
/// </summary>
public abstract class AppException(string message, int statusCode, string title) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}
