using ClinicaVeterinaria.Models;

namespace ClinicaVeterinaria.Interfaces
{
    public interface IRepositorioCitas
    {
        public List<Cita> getCitas(int id);
        public List<Cita> getAllCitas();

        List<Cita> GetCitasDeHoy();
        int GetCitasPendientes();

        List<Cita> GetCitasPorFecha(DateTime fecha);

        Task<bool> AddCita(CrearCita cita);

        public List<Cita> getCitasNoCompletadas();

        public void EliminarCita(int id);

        public List<Cita> getCitasbyIdEmple(int id);
        public List<Cita> getCitasHoybyIdEmple(int id);

        public Cita getCitabyId(int id);
        

    }
}
