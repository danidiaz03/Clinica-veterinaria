namespace ClinicaVeterinaria.Models
{
    public class AtenderCitaViewModel
    {
        public Cita Cita { get; set; }
        public AtenderCita Atendercita { get; set; }

        public List<Mascota> Mascotas { get; set; }
    }
}
