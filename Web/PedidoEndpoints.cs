using System.Security.Claims;
using RestApi.Entidades;
using RestApi.Negocio;
namespace RestApi.Web;

public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/pedidos");

        // El cliente, desde la mesa: sin token
        g.MapPost("", (NuevoPedido np, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                var p = await s.CrearAsync(np);
                return Results.Created($"/pedidos/{p.Id}", p);
            }));

        // El personal ve lo que está en curso
        g.MapGet("/activos", async (PedidoServicio s) =>
            Results.Ok(await s.ActivosAsync()))
         .RequireAuthorization("Personal");

        // Mesero o cocina avanzan el estado
        g.MapPatch("/{id:int}/avanzar",
            (int id, ClaimsPrincipal user, PedidoServicio s) =>
            Respuestas.Manejar(async () => Results.Ok(
                await s.AvanzarAsync(id,
                    int.Parse(user.FindFirstValue("sub")!),
                    user.FindFirstValue("role")!))))
         .RequireAuthorization("Personal");
    }
}