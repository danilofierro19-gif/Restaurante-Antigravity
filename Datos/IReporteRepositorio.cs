using RestApi.Entidades;

namespace RestApi.Datos;

public interface IReporteRepositorio
{
    Task<List<EstadoConteoDto>> PorEstadoAsync(DateTime desde, DateTime hasta);
    Task<(decimal Total, int Pedidos)> VentasAsync(DateTime desde, DateTime hasta);
    Task<List<PlatoVendidoDto>> TopPlatosAsync(DateTime desde, DateTime hasta);
}