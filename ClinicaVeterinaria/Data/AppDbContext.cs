using ClinicaVeterinaria.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVeterinaria.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TipoEmple> tipos { get; set; }
        public DbSet<Empleado> empleados { get; set; }

        public DbSet<Cliente> clientes { get; set; }

        public DbSet<Mascota> mascotas { get; set; }
        
        public DbSet<Diagnostico> diagnosticos { get; set; }

        public DbSet<TipoMascota> tipoMascotas { get; set; }

        public DbSet<Cita> citas { get; set; }

    }
}
