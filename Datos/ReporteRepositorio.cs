using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Datos;

public class ReporteRepositorio(RestauranteContext db) : IReporteRepositorio
{
    // Pedidos del día por estado → GROUP BY Estado
    public Task<List<EstadoConteoDto>> PorEstadoAsync(DateTime desde, DateTime hasta) =>
        db.Pedidos.AsNoTracking()
            .Where(p => p.Fecha >= desde && p.Fecha < hasta)
            .GroupBy(p => p.Estado)
            .Select(g => new EstadoConteoDto(g.Key, g.Count()))
            .ToListAsync();

    // Total vendido y cantidad de pedidos entregados (base del ticket promedio)
    public async Task<(decimal Total, int Pedidos)> VentasAsync(DateTime desde, DateTime hasta)
    {
        var entregados = db.Pedidos.AsNoTracking()
            .Where(p => p.Fecha >= desde && p.Fecha < hasta
                     && p.Estado == EstadosPedido.Entregado);

        var total = await entregados
            .SelectMany(p => p.Detalles)
            .SumAsync(d => (decimal?)(d.Cantidad * d.PrecioUnitario)) ?? 0m;

        var cantidad = await entregados.CountAsync();
        return (total, cantidad);
    }

    // Top 5 platos → GROUP BY plato, ordenado por cantidad
    public Task<List<PlatoVendidoDto>> TopPlatosAsync(DateTime desde, DateTime hasta) =>
        db.Pedidos.AsNoTracking().IgnoreQueryFilters()
            .Where(p => p.Fecha >= desde && p.Fecha < hasta
                     && p.Estado == EstadosPedido.Entregado)
            .SelectMany(p => p.Detalles)
            .GroupBy(d => new { d.PlatoId, d.Plato!.Nombre })
            .OrderByDescending(g => g.Sum(d => d.Cantidad))
            .Take(5)
            .Select(g => new PlatoVendidoDto(
                g.Key.Nombre,
                g.Sum(d => d.Cantidad),
                g.Sum(d => d.Cantidad * d.PrecioUnitario)))
            .ToListAsync();
}