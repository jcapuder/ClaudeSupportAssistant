using System.Text.Json.Serialization;
using ClaudeSupportAssistant.API.Middleware;
using ClaudeSupportAssistant.API.Repositories;
using ClaudeSupportAssistant.API.Services;

namespace ClaudeSupportAssistant.API.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>Controllerji, JSON, OpenAPI in enotna obravnava napak.</summary>
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers().AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

        // OpenAPI generator bere te nastavitve, ne MVC-jevih, zato morajo biti enake.
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Instance = context.HttpContext.Request.Path);

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddOpenApi();

        return services;
    }

    /// <summary>Servisi in repozitoriji aplikacije.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        // Singleton, ker hrani podatke v pomnilniku. EF Core implementacija mora biti Scoped.
        services.AddSingleton<ITicketRepository, InMemoryTicketRepository>();

        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ICurveGeneratorService, CurveGeneratorService>();

        return services;
    }
}
