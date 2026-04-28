using Microsoft.EntityFrameworkCore;
using ParcialPosta.Models;

namespace ParcialPosta.Datos
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Vehiculo> Vehiculos { get; set; }

        public DbSet<TipoVehiculo> TipoVehiculo { get; set; }

        public object RegistradosPorTipo { get; internal set; }
            
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Vehiculo>()
                .HasOne(v => v.TipoVehiculo)
                .WithMany(t => t.Vehiculos)
                .HasForeignKey(v => v.IdTipoVehiculo);
        }
    }
}
