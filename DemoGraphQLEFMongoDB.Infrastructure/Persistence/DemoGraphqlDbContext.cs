using DemoGraphQLEFMongoDB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace DemoGraphQLEFMongoDB.Infrastructure.Persistence
{
    public class DemoGraphqlDbContext : DbContext
    {
        public DemoGraphqlDbContext(DbContextOptions options) : base(options)
        {
            Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }
       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().ToCollection("usuarios");
            modelBuilder.Entity<Categoria>().ToCollection("categorias");
            modelBuilder.Entity<Producto>().ToCollection("productos");
            modelBuilder.Entity<Factura>().ToCollection("facturas");
            modelBuilder.Entity<DetalleFactura>().ToCollection("detalles_factura");            
        }
    }
}
