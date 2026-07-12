using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Interfaces
{
    public interface IRepositorioDiagnosticos
    {
        Task AddDiagnostico(AtenderCita a);

        public List<Diagnostico> getAllDiagnosticos();

        public Diagnostico GetDiagnosticobyIdCita(int id);
    }
}
