using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio;

public class ReporteServicio(IReporteRepositorio repo)
{
    public async Task<ReporteDiaDto> DiaAsync(DateOnly fecha)
    {
        var desde = fecha.ToDateTime(TimeOnly.MinValue);  // 00:00 del día
        var hasta = desde.AddDays(1);                     // 00:00 del siguiente

        var porEstado = await repo.PorEstadoAsync(desde, hasta);
        var (total, entregados) = await repo.VentasAsync(desde, hasta);
        var top = await repo.TopPlatosAsync(desde, hasta);

        var ticket = entregados == 0 ? 0 : Math.Round(total / entregados, 2);

        return new ReporteDiaDto(fecha, porEstado.Sum(e => e.Cantidad),
                                 total, ticket, top, porEstado);
    }
}