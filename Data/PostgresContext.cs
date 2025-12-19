using Microsoft.EntityFrameworkCore;
using TiendaWeb.Api.Models;

namespace TiendaWeb.Api.Data;

public class PostgresContext : DbContext
{
    public PostgresContext(DbContextOptions<PostgresContext> options)
        : base(options) { }

    public DbSet<Producto> Productos { get; set; } = null!;
    public DbSet<Categoria> Categorias { get; set; } = null!;

    public DbSet<Cliente> Clientes { get; set; } = null!;

    public DbSet<Carrito> Carritos { get; set; } = null!;
    public DbSet<Pedido> Pedidos { get; set; } = null!;
    public DbSet<DetallePedido> DetallePedidos { get; set; } = null!;
    public DbSet<Pago> Pagos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>().ToTable("productos");
        modelBuilder.Entity<Categoria>().ToTable("categorias");

        modelBuilder.Entity<Cliente>().ToTable("clientes");

        modelBuilder.Entity<Carrito>().ToTable("carritos");
        modelBuilder.Entity<Pedido>().ToTable("pedidos");
        modelBuilder.Entity<DetallePedido>().ToTable("detalle_pedidos");
        modelBuilder.Entity<Pago>().ToTable("pagos");

        // relationships
        modelBuilder.Entity<Carrito>()
            .HasOne(c => c.Producto)
            .WithMany()
            .HasForeignKey(c => c.ProductoId);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId);

        modelBuilder.Entity<Pedido>()
            .HasMany(p => p.DetallePedidos)
            .WithOne(d => d.Pedido)
            .HasForeignKey(d => d.PedidoId);

        modelBuilder.Entity<DetallePedido>()
            .HasOne(d => d.Producto)
            .WithMany()
            .HasForeignKey(d => d.ProductoId);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Pedido)
            .WithMany()
            .HasForeignKey(p => p.PedidoId);
    }
}
