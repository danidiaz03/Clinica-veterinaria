using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Repositorios
{
    public class RepositorioTipos:IRepositorioTipos
    {
        private readonly AppDbContext _context;

        public RepositorioTipos(AppDbContext context)
        {
            _context = context;
        }

        public List<TipoEmple> getTipos()
        {
            return this._context.tipos.ToList();
        }
    }
}
