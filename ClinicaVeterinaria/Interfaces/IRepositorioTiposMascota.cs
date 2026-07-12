using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Interfaces
{
    public interface IRepositorioTiposMascota
    {
        public List<TipoMascota> getTiposMascotas();
    }
}
