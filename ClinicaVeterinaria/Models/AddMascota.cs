using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    public class AddMascota
    {
        public Mascota mascota { get; set; }
        public int id { get; set; }

        public List<TipoMascota>? tipos { get; set; }
    }
}
