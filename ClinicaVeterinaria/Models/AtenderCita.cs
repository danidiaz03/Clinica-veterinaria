using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class AtenderCita
    {

        [Required]
        public int IdCita { get; set; }
        
        [Required]
        public int IdEmpleado { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
        public string Descripcion { get; set; }
        
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
        public string? Tratamiento { get; set; }

    }
}
