using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;
using Restaurante.Entidades;

public class RestauranteContext : DbContext
{
    public RestauranteContext(DbContextOptions<RestauranteContext> options)
        : base(options)
    {
    }

    public DbSet<Plato> Platos => Set<Plato>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Mesa> Mesas => Set<Mesa>();         // NUEVO
    public DbSet<Usuario> Usuarios => Set<Usuario>(); // NUEVO

    // Agrega estos dos DbSet aquí:
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> Detalles => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Plato>(e =>
        {
            e.Property(p => p.Precio).HasPrecision(10, 2);
            e.Property(p => p.Descripcion).IsRequired(false);
            e.Ignore(p => p.Categoria);   // viene del JOIN
            e.HasQueryFilter(p => p.Disponible);
        });

        // Agrega estas líneas al final dentro de OnModelCreating:
        mb.Entity<DetallePedido>(e =>
        {
            e.ToTable("DetallesPedido");
            e.Property(d => d.PrecioUnitario).HasPrecision(10, 2);
        });

        mb.Entity<Pedido>()
          .HasMany(p => p.Detalles)
          .WithOne()
          .HasForeignKey(d => d.PedidoId);
    }
}