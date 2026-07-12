using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Interfaces
{
    public interface IRepositorioMascotas
    {
        public List<Mascota> getMascotasbyCliente(int id);
        public Mascota getMascota(int id);
        Task addMascota(AddMascota a);
        Task EliminarMascota(int id);
        int GetTotalMascotas();
        public List<Mascota> getAllMascotas();

        public List<Mascota> getMascotasporIdCitas(List<int> ids);

    }
}
