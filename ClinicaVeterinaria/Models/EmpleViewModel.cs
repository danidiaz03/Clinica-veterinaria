using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class EmpleViewModel
    {
        [Required]
        public int IdEmple { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Solo se permiten 50 caracteres como mucho")]
        public string Nombre { get; set; }

        [Required]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "El teléfono tiene que tener 9 dígitos")]
        public string telefono { get; set; }

        [Required]
        [RegularExpression(@"^\d{8}[A-HJ-NP-TV-Z]$", ErrorMessage = "El formato del DNI no es válido.")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "Longitud errónea")]
        public string DNI { get; set; }

        [Required(ErrorMessage = "Rellena este campo")]
        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres")]
        public string Correo { get; set; }

        [Required]
        public string Tipo { get; set; }

    }
}
