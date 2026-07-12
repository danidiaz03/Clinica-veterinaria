using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Interfaces
{
    public interface IRepositorioEmpleados
    {
        public List<Empleado> GetEmpleados();

        public Boolean isTlfnUsed(string tlfn);
        public Boolean isDNIUsed(string dni);
        public Boolean isCorreoUsed(string correo);
        Task addUser(RegistroEmpleado r);

        public List<Empleado> getVeterinarios();
        public Empleado LogInUser(LoginViewModel l);

        public Empleado getEmplebyId(int id);
        public Empleado getEmplebyCorreo(string correo);
        public Task UpdateEmple(EmpleViewModel e);

        public Task DeleteEmple(int id);


    }
}
