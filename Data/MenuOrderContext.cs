using MenuOrderAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MenuOrderAPI.Data
{
    public class MenuOrderContext : DbContext
    {
        public MenuOrderContext(DbContextOptions<MenuOrderContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Plato> Platos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItemsPedido { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("usuarios");
            modelBuilder.Entity<Plato>().ToTable("platos");
            modelBuilder.Entity<Pedido>().ToTable("pedidos");
            modelBuilder.Entity<ItemPedido>().ToTable("items_pedido");

            modelBuilder.Entity<Pedido>()
                .HasMany(p => p.Items)
                .WithOne(i => i.Pedido)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Nombres de columnas en snake_case para coincidir con MySQL
            modelBuilder.Entity<Usuario>(e => {
                e.Property(u => u.Id).HasColumnName("id");
                e.Property(u => u.Nombre).HasColumnName("nombre");
                e.Property(u => u.Email).HasColumnName("email");
                e.Property(u => u.Password).HasColumnName("password");
                e.Property(u => u.FechaRegistro).HasColumnName("fecha_registro");
            });

            modelBuilder.Entity<Plato>(e => {
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.Nombre).HasColumnName("nombre");
                e.Property(p => p.Descripcion).HasColumnName("descripcion");
                e.Property(p => p.Precio).HasColumnName("precio");
                e.Property(p => p.Categoria).HasColumnName("categoria");
                e.Property(p => p.Imagen).HasColumnName("imagen");
                e.Property(p => p.Disponible).HasColumnName("disponible");
            });

            modelBuilder.Entity<Pedido>(e => {
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.CodigoPedido).HasColumnName("codigo_pedido");
                e.Property(p => p.EmailCliente).HasColumnName("email_cliente");
                e.Property(p => p.NombreCliente).HasColumnName("nombre_cliente");
                e.Property(p => p.Mesa).HasColumnName("mesa");
                e.Property(p => p.Total).HasColumnName("total");
                e.Property(p => p.MetodoPago).HasColumnName("metodo_pago");
                e.Property(p => p.Estado).HasColumnName("estado");
                e.Property(p => p.Fecha).HasColumnName("fecha");
            });

            modelBuilder.Entity<ItemPedido>(e => {
                e.Property(i => i.Id).HasColumnName("id");
                e.Property(i => i.PedidoId).HasColumnName("pedido_id");
                e.Property(i => i.NombrePlato).HasColumnName("nombre_plato");
                e.Property(i => i.Precio).HasColumnName("precio");
                e.Property(i => i.Cantidad).HasColumnName("cantidad");
            });
        }
    }
}