using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.DTOs.Pedido.Response;
using AppVentasAPI.DTOs.Producto.Response;
using AppVentasAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppVentasAPI.Data.Context
{
    public class CoreDBContext : DbContext
    {
        public CoreDBContext(DbContextOptions<CoreDBContext> options) : base(options) { }

        public DbSet<Agencia> Agencia { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<ClienteCondicionPago> ClienteCondicionPago { get; set; }
        public DbSet<Tienda> Tiendas { get; set; }
        public DbSet<CondicionPago> CondicionPago { get; set; }
        public DbSet<LineaCreditoCliente> LineaCreditoCliente { get; set; }
        public DbSet<ListaPrecioDetalle> ListaPrecioDetalle { get; set; }
        public DbSet<ListaPrecio> ListaPrecio { get; set; }
        public DbSet<PaqueteCondicionPago> PaqueteCondicionPago { get; set; }
        public DbSet<PresupuestoVendedor> PresupuestoVendedor { get; set; }
        public DbSet<Vendedor> Vendedor { get; set; }
        public DbSet<Pedido> Pedido { get; set; }
        public DbSet<Producto> Producto { get; set; }
        public DbSet<ProductoPorPedido> ProductoPorPedidos { get; set; }
        public DbSet<Paquete> Paquetes { get; set; }
        public DbSet<NotaCredito> NotaCredito { get; set; }
        public DbSet<ProductoXPaquete> ProductoXPaquetes { get; set; }
        public DbSet<PrePedido> PrePedido { get; set; }
        public DbSet<PrePedidoDetalle> PrePedidoDetalle { get; set; }
        public DbSet<ProductoPorPrePedido> ProductoPorPrePedido { get; set; }
        public DbSet<ProductoVendedorOSIS> ProductosVendedorOSIS { get; set; }
        public DbSet<DatosVendedorOSIS> DatosVendedorOSIS { get; set; }
        public DbSet<PedidosVendedorOSIS> PedidosVendedorOSIS { get; set; }
        public DbSet<ClientesVendedorOSIS> ClientesVendedorOSIS { get; set; }
        public DbSet<DireccionesClienteOSIS> DireccionesClienteOSIS { get; set; }
        public DbSet<CondicionesPagoOSIS> CondicionesPagoOSIS { get; set; }
        public DbSet<ProductoAppVentas> ProductoAppVentas {  get; set; }
        public DbSet<ProductoListadoOSIS> ProductoListadoOSIS {  get; set; }
        public DbSet<PrecioProducto> PrecioProducto { get; set; }
        public DbSet<ResultadoPedido> ResultadoPedido { get; set; }
        public DbSet<ImagenDTO> ImagenDTO {  get; set; }
        public DbSet<ProductosSurtidosAppVenta> ProductosSurtidosAppVenta {  get; set; }
        public DbSet<ProductoSinDistribucionEmpaqueAppVenta> ProductosSinDistribucionEmpaqueAppVenta { get; set; }
        public DbSet<CodigoVendedor> CodigoVendedor {  get; set; }
        public DbSet<PedidosClienteDTO> PedidosClienteDTO { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductoVendedorOSIS>().HasNoKey();
            modelBuilder.Entity<DatosVendedorOSIS>().HasNoKey();
            modelBuilder.Entity<ClientesVendedorOSIS>().HasNoKey();
            modelBuilder.Entity<DireccionesClienteOSIS>().HasNoKey();
            modelBuilder.Entity<CondicionesPagoOSIS>().HasNoKey();
            modelBuilder.Entity<ProductoListadoOSIS>().HasNoKey();
            modelBuilder.Entity<PrecioProducto>().HasNoKey();
            modelBuilder.Entity<ResultadoPedido>().HasNoKey();
            modelBuilder.Entity<PedidosClienteDTO>().HasNoKey();
            modelBuilder.Entity<ImagenDTO>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });
        }
    }
}
