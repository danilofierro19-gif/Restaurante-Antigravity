using RestApi.Entidades;
using Restaurante.Entidades;
namespace RestApi.Datos;

public interface IPedidoRepositorio
{
    Task<Mesa?> MesaPorNumeroAsync(int numero);
    Task<Dictionary<int, Plato>> PlatosDisponiblesAsync(List<int> ids);
    Task AgregarAsync(Pedido p);
    Task<Pedido?> ObtenerAsync(int id);
    Task<List<Pedido>> ActivosAsync();
    Task GuardarAsync();
}