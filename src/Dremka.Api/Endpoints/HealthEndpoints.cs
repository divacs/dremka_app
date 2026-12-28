namespace Dremka.Api.Endpoints;

/// <summary>Adresa za proveru rada aplikacije.</summary>
public static class HealthEndpoints
{
    /// <summary>GET /health: 200 kad baza radi, 503 kad ne radi. Odgovor ne sadrži detalje greške.</summary>
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health");
        return app;
    }
}
