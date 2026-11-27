public record ItemPedido(int PlatoId, int Cantidad);
public record NuevoPedido(int MesaNumero,
                          string? Observacion,
                          List<ItemPedido> Items);

// Lo que responde la API
public record PedidoDto(int Id, int Mesa,
                        string Estado, decimal Total);

public static class EstadosPedido
{
    public const string Pendiente = "Pendiente";
    public const string Confirmado = "Confirmado";
    public const string EnPreparacion = "EnPreparacion";
    public const string Listo = "Listo";
    public const string Entregado = "Entregado";
}