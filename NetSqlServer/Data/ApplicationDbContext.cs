using Microsoft.EntityFrameworkCore;
using NetSqlServer.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace NetSqlServer.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>().ToTable("Empleados");

            // Configuración adicional si es necesaria
            modelBuilder.Entity<Empleado>()
                .HasIndex(e => e.Email)
                .IsUnique();
        }
    }
}
