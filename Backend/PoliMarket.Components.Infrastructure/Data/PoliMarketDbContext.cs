using Microsoft.EntityFrameworkCore;
using PoliMarket.Models.Entities;

namespace PoliMarket.Components.Infrastructure.Data;

public class PoliMarketDbContext : DbContext
{
    public PoliMarketDbContext(DbContextOptions<PoliMarketDbContext> options) : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }
    public DbSet<MovimientoInventario> MovimientosInventario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
            entity.Property(e => e.UnidadMedida).HasMaxLength(20).HasDefaultValue("Unidad");
        });

        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(50).IsRequired();
            entity.Property(e => e.IdProducto).HasMaxLength(50).IsRequired();
            entity.Property(e => e.TipoMovimiento).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Motivo).HasMaxLength(200);
            entity.Property(e => e.DocumentoReferencia).HasMaxLength(50);
            entity.Property(e => e.UsuarioResponsable).HasMaxLength(100).IsRequired();

            entity.HasOne(e => e.Producto)
                  .WithMany(p => p.Movimientos)
                  .HasForeignKey(e => e.IdProducto)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
