using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;
namespace RestApi.Datos;

public class PedidoRepositorio(RestauranteContext db)
    : IPedidoRepositorio
{
    public Task<Mesa?> MesaPorNumeroAsync(int numero) =>
        db.Mesas.AsNoTracking()
          .FirstOrDefaultAsync(m => m.Numero == numero);
    // El filtro Disponible ya está en el contexto (clase 2)
    public Task<Dictionary<int, Plato>> PlatosDisponiblesAsync(
        List<int> ids) =>
        db.Platos.AsNoTracking()
          .Where(p => ids.Contains(p.Id))
          .ToDictionaryAsync(p => p.Id);
    public async Task AgregarAsync(Pedido p)
    {
        db.Pedidos.Add(p);           // también agrega sus Detalles
        await db.SaveChangesAsync();
    }

    // Sin AsNoTracking: lo vamos a modificar
    public Task<Pedido?> ObtenerAsync(int id) =>
        db.Pedidos.Include(p => p.Mesa).Include(p => p.Detalles)
          .FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Pedido>> ActivosAsync() =>
        db.Pedidos.AsNoTracking()
          .Include(p => p.Mesa).Include(p => p.Detalles)
          .Where(p => p.Estado != EstadosPedido.Entregado)
          .OrderBy(p => p.Fecha).ToListAsync();
    public Task GuardarAsync() => db.SaveChangesAsync();
}