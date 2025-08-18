using Microsoft.EntityFrameworkCore;
using Farmalytics.Models;

namespace Farmalytics.Data
{
    public class FarmalyticsContext : DbContext
    {
        public DbSet<Medicamento> Medicamentos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<RecetaMedica> RecetasMedicas { get; set; }
        public DbSet<RecetaMedicamento> RecetaMedicamentos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-6D8FTBM\SQLEXPRESS;Database=FarmalyticsDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RecetaMedicamento>()
                .HasKey(rm => new { rm.RecetaMedicaId, rm.MedicamentoId });
        }
    }
}

