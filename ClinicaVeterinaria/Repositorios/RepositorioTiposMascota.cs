using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioTiposMascota:IRepositorioTiposMascota
    {
        private readonly AppDbContext _context;
        public RepositorioTiposMascota(AppDbContext context)
        {
            _context = context;
        }

        public List<TipoMascota> getTiposMascotas()
        {
            return this._context.tipoMascotas.ToList();
        }

    }
}
