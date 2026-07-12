namespace ClinicaVeterinaria.Models
{
    public class ClienteInfoView
    {
        public Cliente cliente {  get; set; }
        public List<Mascota>? mascotas { get; set; }
    }
}
