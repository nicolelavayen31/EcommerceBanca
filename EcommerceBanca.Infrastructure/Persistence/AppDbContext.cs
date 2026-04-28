using EcommerceBanca.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.Json;

namespace EcommerceBanca.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor) 
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Tablas de Seguridad
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();

    // Tablas de Clientes y Productos
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();

    // Tablas de E-commerce (Carrito y Órdenes)
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<CarritoDetalle> CarritosDetalle => Set<CarritoDetalle>();
    public DbSet<Orden> Ordenes => Set<Orden>();
    public DbSet<OrdenDetalle> OrdenesDetalle => Set<OrdenDetalle>();

    // Auditoría
    public DbSet<LogAccion> Logs => Set<LogAccion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>().ToTable("sc_usuario").HasKey(x => x.IdUsuario);
        modelBuilder.Entity<Rol>().ToTable("sc_rol").HasKey(x => x.IdRol);
        modelBuilder.Entity<Cliente>().ToTable("gn_cliente").HasKey(x => x.IdCliente);
        modelBuilder.Entity<Categoria>().ToTable("pr_categoria").HasKey(x => x.IdCategoria);
        modelBuilder.Entity<Producto>().ToTable("pr_producto").HasKey(x => x.IdProducto);
        modelBuilder.Entity<LogAccion>().ToTable("lg_log_accion").HasKey(x => x.Id);
        
        // Tablas Transaccionales
        modelBuilder.Entity<Carrito>().ToTable("tr_carrito").HasKey(x => x.IdCarrito);
        modelBuilder.Entity<CarritoDetalle>().ToTable("tr_carrito_detalle").HasKey(x => x.IdCarritoDetalle);
        modelBuilder.Entity<Orden>().ToTable("tr_orden").HasKey(x => x.IdOrden);
        modelBuilder.Entity<OrdenDetalle>().ToTable("tr_orden_detalle").HasKey(x => x.IdOrdenDetalle);

        // Relación Usuario-Rol
        modelBuilder.Entity<Usuario>()
            .HasOne(x => x.Rol)
            .WithMany(x => x.Usuarios)
            .HasForeignKey(x => x.IdRol);
    }

    // INTERCEPTOR DE AUDITORÍA SENIOR
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var usuarioActual = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Sistema_Anonimo";

        var entries = ChangeTracker.Entries()
            .Where(e => (e.State == EntityState.Added || 
                         e.State == EntityState.Modified || 
                         e.State == EntityState.Deleted) 
                        && e.Entity is not LogAccion) 
            .ToList();

        foreach (var entry in entries)
        {
            var log = new LogAccion
            {
                Tabla = entry.Entity.GetType().Name,
                Accion = entry.State.ToString(),
                RegistroId = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString() ?? "0",
                Fecha = DateTime.UtcNow,
                Usuario = usuarioActual,
                DatosNuevos = entry.State != EntityState.Deleted ? JsonSerializer.Serialize(entry.CurrentValues.ToObject()) : "Eliminado",
                DatosAnteriores = entry.State != EntityState.Added ? JsonSerializer.Serialize(entry.OriginalValues.ToObject()) : "Nuevo"
            };

            this.Logs.Add(log); 
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}