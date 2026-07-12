using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class CrearCita
    {
        [Key]
        public int Id { get; set; }

        public int IdMascota { get; set; }

        public int IdEmple { get; set; }

        public DateTime FechaCita { get; set; }

        [Required(ErrorMessage = "Especifica el motivo de la consulta")]
        public string Motivo { get; set; }

        [Required(ErrorMessage = "Añada una observación")]
        public string Observaciones { get; set; }

        public bool Completada { get; set; } = false;

        public DateTime? CreadaEn { get; set; } = DateTime.Now;
    }


}
