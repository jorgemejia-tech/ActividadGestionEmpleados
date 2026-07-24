using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionEmpleados.Contexto
{
    public class Context : DbContext
    {
        public DbSet<GestionEmpleados.Clases.Empleado> Empleados { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ajusta Server, Database, User Id y Password a tu instancia de SQL Server
            optionsBuilder.UseSqlServer("Server=JORGITO\\MSSQLSERVER_2026;Database=MejiaGestionEmpleados;User Id=sa;Password=123456;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GestionEmpleados.Clases.Empleado>(entity =>
            {
                entity.HasKey(e => e.Cedula);
                entity.Property(e => e.Nombres).HasMaxLength(100);
                entity.Property(e => e.Apellidos).HasMaxLength(100);
                entity.Property(e => e.FechaNacimiento);
                entity.Property(e => e.FechaIngreso);
                entity.Property(e => e.Sexo).HasMaxLength(50);
                entity.Property(e => e.Estado_civil).HasMaxLength(50);
                entity.Property(e => e.Tiene_seguro_medico);
                entity.Property(e => e.Direccion).HasMaxLength(200);
                entity.Property(e => e.Departamento).HasMaxLength(100);
                entity.Property(e => e.Cargo).HasMaxLength(100);
                entity.Property(e => e.Nivel_educacion).HasMaxLength(100);
                entity.Property(e => e.Salario_base);
                entity.Property(e => e.Anios_experiencia);
                entity.Property(e => e.Horas_extras);
                entity.Property(e => e.Correo).HasMaxLength(150);
                entity.Property(e => e.Telefono).HasMaxLength(20);
            });
        }
    }
}
