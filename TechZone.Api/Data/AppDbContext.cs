using TechZone.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TechZone.Api.Data;

// Contexto de EF Core para SQL Server (base local). Sus migraciones están en Migrations/.
// PostgreSqlDbContext hereda de esta clase para usar el MISMO modelo con PostgreSQL (Render).
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Lo usa PostgreSqlDbContext para pasar sus propias opciones (proveedor Npgsql).
    protected AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<DetalleCarrito> DetallesCarrito => Set<DetalleCarrito>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    // Las fechas se guardan en UTC. SQL Server (datetime2) no guarda la zona horaria,
    // así que al leerlas se marcan como UTC para que el JSON lleve la "Z" y React
    // las convierta bien a la hora local.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<FechaUtcConverter>();
    }

    private class FechaUtcConverter : Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>
    {
        public FechaUtcConverter()
            : base(fecha => fecha, fecha => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)) { }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Usuario ----------
        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(u => u.Id);
            e.Property(u => u.Nombre).IsRequired().HasMaxLength(80);
            e.Property(u => u.Apellidos).IsRequired().HasMaxLength(120);
            e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Telefono).HasMaxLength(20);
            e.Property(u => u.Rol).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- Categoria ----------
        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("Categorias");
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(80);
            e.Property(c => c.Descripcion).HasMaxLength(300);
        });

        // ---------- Producto ----------
        modelBuilder.Entity<Producto>(e =>
        {
            e.ToTable("Productos", t =>
            {
                t.HasCheckConstraint("CK_Productos_Precio", "\"Precio\" > 0");
                t.HasCheckConstraint("CK_Productos_Stock", "\"Stock\" >= 0");
            });
            e.HasKey(p => p.Id);
            e.Property(p => p.Nombre).IsRequired().HasMaxLength(150);
            e.Property(p => p.Descripcion).HasMaxLength(1000);
            e.Property(p => p.Precio).HasPrecision(10, 2);
            e.Property(p => p.ImagenUrl).IsRequired().HasMaxLength(500);
            e.HasOne(p => p.Categoria).WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Direccion ----------
        modelBuilder.Entity<Direccion>(e =>
        {
            e.ToTable("Direcciones");
            e.HasKey(d => d.Id);
            e.Property(d => d.Calle).IsRequired().HasMaxLength(150);
            e.Property(d => d.CodigoPostal).IsRequired().HasMaxLength(5);
            e.HasOne(d => d.Usuario).WithMany(u => u.Direcciones)
                .HasForeignKey(d => d.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Carrito (1 a 1 con Usuario) ----------
        modelBuilder.Entity<Carrito>(e =>
        {
            e.ToTable("Carritos");
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.UsuarioId).IsUnique();
            e.HasOne(c => c.Usuario).WithOne(u => u.Carrito)
                .HasForeignKey<Carrito>(c => c.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DetalleCarrito>(e =>
        {
            e.ToTable("DetallesCarrito");
            e.HasKey(d => d.Id);
            e.HasIndex(d => new { d.CarritoId, d.ProductoId }).IsUnique(); // un renglón por producto
            e.HasOne(d => d.Carrito).WithMany(c => c.Detalles)
                .HasForeignKey(d => d.CarritoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Producto).WithMany()
                .HasForeignKey(d => d.ProductoId).OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Pedido ----------
        modelBuilder.Entity<Pedido>(e =>
        {
            e.ToTable("Pedidos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Folio).IsRequired().HasMaxLength(30);
            e.HasIndex(p => p.Folio).IsUnique();
            e.Property(p => p.Subtotal).HasPrecision(10, 2);
            e.Property(p => p.CostoEnvio).HasPrecision(10, 2);
            e.Property(p => p.Total).HasPrecision(10, 2);
            e.Property(p => p.MetodoPago).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(p => p.Estado);
            e.HasOne(p => p.Usuario).WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.Direccion).WithMany()
                .HasForeignKey(p => p.DireccionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetallePedido>(e =>
        {
            e.ToTable("DetallesPedido");
            e.HasKey(d => d.Id);
            e.Property(d => d.PrecioUnitario).HasPrecision(10, 2);
            e.Property(d => d.Subtotal).HasPrecision(10, 2);
            e.HasOne(d => d.Pedido).WithMany(p => p.Detalles)
                .HasForeignKey(d => d.PedidoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Producto).WithMany()
                .HasForeignKey(d => d.ProductoId).OnDelete(DeleteBehavior.Restrict);
        });

        SembrarCatalogo(modelBuilder);
    }

    // Datos iniciales con HasData: solo las categorías (las mismas que tiene DummyJSON).
    // Los productos NO se escriben aquí: el administrador los importa con sus fotos reales
    // desde la API externa DummyJSON (panel admin → Importar productos).
    private static void SembrarCatalogo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Laptops", Descripcion = "Portátiles para trabajo, escuela y gaming" },
            new Categoria { Id = 2, Nombre = "Smartphones", Descripcion = "Teléfonos inteligentes de última generación" },
            new Categoria { Id = 3, Nombre = "Tablets", Descripcion = "Tabletas para estudiar, trabajar y entretenerse" },
            new Categoria { Id = 4, Nombre = "Accesorios", Descripcion = "Audífonos, cargadores, fundas y más para tu celular" }
        );
    }
}
