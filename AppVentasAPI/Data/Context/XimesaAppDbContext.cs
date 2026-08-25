using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.DTOs.Pedido.Response;
using Microsoft.EntityFrameworkCore;

namespace AppVentasAPI.Data.Context
{
    public class XimesaAppDbContext : DbContext
    {
        public XimesaAppDbContext(DbContextOptions<XimesaAppDbContext> options) : base(options) { }
        public DbSet<ResultadoPedido> ResultadoPedido { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ResultadoPedido>().HasNoKey();
        }
    }
}
