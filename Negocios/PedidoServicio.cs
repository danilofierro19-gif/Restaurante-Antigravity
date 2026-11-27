using RestApi.Datos;
using RestApi.Entidades;
using Restaurante.Entidades;

namespace RestApi.Negocio;

public class PedidoServicio(IPedidoRepositorio repo)
{
    private static readonly Dictionary<string, (string Siguiente, string Rol)>
        Flujo = new()
        {
            [EstadosPedido.Pendiente] = (EstadosPedido.Confirmado, Roles.Mesero),
            [EstadosPedido.Confirmado] = (EstadosPedido.EnPreparacion, Roles.Cocina),
            [EstadosPedido.EnPreparacion] = (EstadosPedido.Listo, Roles.Cocina),
            [EstadosPedido.Listo] = (EstadosPedido.Entregado, Roles.Mesero),
        };

    public async Task<List<PedidoDto>> ActivosAsync() =>
        (await repo.ActivosAsync())
            .Select(p => ADto(p, p.Mesa!.Numero))
            .ToList();

    public async Task<PedidoDto> CrearAsync(NuevoPedido np)
    {
        if (np.Items is null || np.Items.Count == 0)
            throw new ArgumentException("El pedido no tiene platos.");

        if (np.Items.Any(i => i.Cantidad is < 1 or > 20))
            throw new ArgumentException("Cada cantidad va de 1 a 20.");

        var mesa = await repo.MesaPorNumeroAsync(np.MesaNumero)
            ?? throw new KeyNotFoundException(
                $"No existe la mesa {np.MesaNumero}.");

        var ids = np.Items.Select(i => i.PlatoId).Distinct().ToList();
        var platos = await repo.PlatosDisponiblesAsync(ids);
        var faltan = ids.Where(id => !platos.ContainsKey(id)).ToList();

        if (faltan.Count > 0)
            throw new ArgumentException(
                $"Platos no disponibles: {string.Join(", ", faltan)}.");

        var pedido = new Pedido
        {
            MesaId = mesa.Id,
            Fecha = DateTime.Now,
            Estado = EstadosPedido.Pendiente,
            Observacion = np.Observacion?.Trim(),
            Detalles = np.Items.Select(i => new DetallePedido
            {
                PlatoId = i.PlatoId,
                Cantidad = i.Cantidad,
                PrecioUnitario = platos[i.PlatoId].Precio
            }).ToList()
        };

        await repo.AgregarAsync(pedido);
        return ADto(pedido, mesa.Numero);
    }

    public async Task<PedidoDto> AvanzarAsync(int id, int usuarioId, string rol)
    {
        var p = await repo.ObtenerAsync(id)
            ?? throw new KeyNotFoundException($"No existe el pedido {id}.");

        if (!Flujo.TryGetValue(p.Estado, out var paso))
            throw new InvalidOperationException("El pedido ya fue entregado.");
        if (paso.Rol != rol)
            throw new InvalidOperationException($"Ahora le toca a: {paso.Rol}.");

        p.Estado = paso.Siguiente;
        if (p.Estado == EstadosPedido.Confirmado)
            p.UsuarioId = usuarioId;

        await repo.GuardarAsync();
        return ADto(p, p.Mesa!.Numero);
    }

    private static PedidoDto ADto(Pedido p, int mesa) =>
        new(p.Id, mesa, p.Estado,
            p.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario));
}