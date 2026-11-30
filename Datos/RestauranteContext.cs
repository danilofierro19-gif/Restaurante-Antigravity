using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;
using Microsoft.Extensions.Logging;
public class RestauranteContext : DbContext
{
    public RestauranteContext(DbContextOptions<RestauranteContext> options)
        : base(options)
    {
    }

    public DbSet<Plato> Platos => Set<Plato>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Mesa> Mesas => Set<Mesa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> Detalles => Set<DetallePedido>();
    protected override void OnConfiguring(DbContextOptionsBuilder o) =>
    o.LogTo(Console.WriteLine,
            new[] { DbLoggerCategory.Database.Command.Name },
            LogLevel.Information);
    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Plato>(e =>
        {
            e.Property(p => p.Precio).HasPrecision(10, 2);
            e.Property(p => p.Descripcion).IsRequired(false);
            e.Ignore(p => p.Categoria);   // viene del JOIN
            e.HasQueryFilter(p => p.Disponible);
        });

        mb.Entity<DetallePedido>(e =>
        {
            e.ToTable("DetallesPedido");
            e.Property(d => d.PrecioUnitario).HasPrecision(10, 2);
        });

        // Relación corregida para evitar el error de 'PedidoId1'
        mb.Entity<Pedido>()
          .HasMany(p => p.Detalles)
          .WithOne(d => d.Pedido!)
          .HasForeignKey(d => d.PedidoId);

        // Relación del mesero con el pedido
        mb.Entity<Pedido>()
          .HasOne<Usuario>()
          .WithMany()
          .HasForeignKey(p => p.UsuarioId);
    }
}