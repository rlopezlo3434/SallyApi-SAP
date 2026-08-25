using AppVentasAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppVentasAPI.Data.Context
{
    public sealed class AppVentasSapDbContext : DbContext
    {
        public AppVentasSapDbContext(DbContextOptions<AppVentasSapDbContext> options)
            : base(options) { }

        public DbSet<PrePedidoSap> PrePedidosSap => Set<PrePedidoSap>();
        public DbSet<PrePedidoSapDetalle> PrePedidosSapDetalle => Set<PrePedidoSapDetalle>();
        public DbSet<PedidoSap> PedidosSap => Set<PedidoSap>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<PrePedidoSap>(entity =>
            {
                entity.ToTable("PrePedidoSap");
                entity.HasKey(item => item.Id);
                entity.Property(item => item.Id).ValueGeneratedNever();
                entity.Property(item => item.CodigoPrePedido).HasColumnType("varchar(20)");
                entity.Property(item => item.CodigoCliente).HasColumnType("varchar(30)").IsRequired();
                entity.Property(item => item.NombreCliente).HasColumnType("varchar(200)");
                entity.Property(item => item.FechaDocumento).HasColumnType("date");
                entity.Property(item => item.FechaVencimiento).HasColumnType("date");
                entity.Property(item => item.FechaFactura).HasColumnType("date");
                entity.Property(item => item.Moneda).HasColumnType("varchar(10)");
                entity.Property(item => item.Observacion).HasColumnType("varchar(500)");
                entity.Property(item => item.Estado).HasColumnType("varchar(20)").HasDefaultValue("BORRADOR");
                entity.Property(item => item.FechaCreacion).HasColumnType("datetime2");
                entity.Property(item => item.FechaActualizacion).HasColumnType("datetime2");
                entity.Property(item => item.CodigoCorrelacionSap).HasColumnType("varchar(150)");
                entity.HasIndex(item => new { item.CodigoVendedor, item.Estado });
                entity.HasIndex(item => item.NumeroPedidoSap);
                entity.HasIndex(item => item.CodigoPrePedido)
                    .IsUnique()
                    .HasDatabaseName("UX_PrePedidoSap_CodigoPrePedido")
                    .HasFilter("[CodigoPrePedido] IS NOT NULL");

                entity.HasMany(item => item.Detalles)
                    .WithOne(item => item.PrePedidoSap)
                    .HasForeignKey(item => item.PrePedidoSapId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PrePedidoSapDetalle>(entity =>
            {
                entity.ToTable("PrePedidoSapDetalle");
                entity.HasKey(item => item.Id);
                entity.Property(item => item.Id).ValueGeneratedNever();
                entity.Property(item => item.CodigoProducto).HasColumnType("varchar(50)").IsRequired();
                entity.Property(item => item.CodigoGenerico).HasColumnType("varchar(50)");
                entity.Property(item => item.DescripcionProducto).HasColumnType("varchar(500)");
                entity.Property(item => item.Cantidad).HasColumnType("decimal(18,4)");
                entity.Property(item => item.Precio).HasColumnType("decimal(18,6)");
                entity.Property(item => item.Moneda).HasColumnType("varchar(10)");
                entity.Property(item => item.ObservacionProducto).HasColumnType("varchar(500)");
                entity.HasIndex(item => item.PrePedidoSapId);
            });

            modelBuilder.Entity<PedidoSap>(entity =>
            {
                entity.ToTable("PedidosSap");
                entity.HasKey(item => item.Id);
                entity.Property(item => item.Id).ValueGeneratedNever();
                entity.Property(item => item.DocEntry).IsRequired();
                entity.Property(item => item.DocNum).IsRequired();
                entity.Property(item => item.CodigoCorrelacion)
                    .HasMaxLength(100)
                    .IsRequired();
                entity.Property(item => item.FechaCreacion).IsRequired();
                entity.HasIndex(item => item.DocEntry).IsUnique();
                entity.HasIndex(item => item.DocNum);
                entity.HasIndex(item => item.CodigoCorrelacion);
            });
        }
    }
}
