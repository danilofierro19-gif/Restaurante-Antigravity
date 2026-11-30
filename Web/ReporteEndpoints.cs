using RestApi.Negocio;

namespace RestApi.Web;

public static class ReporteEndpoints
{
    public static void MapReporteEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/reportes/dia", async (string? fecha, ReporteServicio s) =>
        {
            DateOnly dia;
            if (string.IsNullOrWhiteSpace(fecha))
                dia = DateOnly.FromDateTime(DateTime.Now);
            else if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd", out dia))
                return Results.BadRequest(new { error = "Fecha inválida. Use AAAA-MM-DD." });

            return Results.Ok(await s.DiaAsync(dia));
        }).RequireAuthorization("SoloAdmin");
    }
}