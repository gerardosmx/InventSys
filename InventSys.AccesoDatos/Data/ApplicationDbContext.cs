using InventSys.Modelos.ViewModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InventSys.AccesoDatos.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MdAlmacen> KAlmacenes { get; set; }
        public DbSet<MdCategorias> KCatego { get; set; }

        public DbSet<MdMarcas> KMarcas { get; set; }
        public DbSet<MdProducto> KProductos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            //modelBuilder.Entity<MdAlmacen>().ToTable("KAlmacenes");
        }
    }
}
