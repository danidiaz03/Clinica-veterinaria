namespace ClinicaVeterinaria.Models
{
    public class CitasMascotasEmpleados
    {
        public List<Mascota> Mascotas { get; set; }
        public List<Cita> Citas { get; set; }
        public List<Cliente> Clientes { get; set; }

        public List<Empleado> Empleados { get; set; }

    }
}
