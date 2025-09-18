using Microsoft.EntityFrameworkCore;

namespace Technicaltest_Company
{
    public class CompanyContext : DbContext
    {
        public DbSet<Empresa> Empresas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Usa la misma cadena de conexión del appsettings.json
                optionsBuilder.UseSqlServer("Server=EMANUEL\\SQLEXPRESS;Database=Technicaltest_CompanyDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}


