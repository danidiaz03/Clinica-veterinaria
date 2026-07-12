using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class RegistroEmpleado
    {
        [Required(ErrorMessage = "Rellena este campo")]
        [MaxLength(50, ErrorMessage = "Solo se permiten 50 caracteres como mucho")]
        public string Nombre { get; set; }

 
        [Required(ErrorMessage = "Rellena este campo")]
        [StringLength(9, ErrorMessage = "El teléfono tiene que tener 9 dígitos")]
        public string telefono { get; set; }


        [Required(ErrorMessage = "Rellena este campo")]
        [RegularExpression(@"^[0-9]{8}[A-Z]$", ErrorMessage = "DNI inválido")]
        [MaxLength(9)]
        public string DNI { get; set; }

        [Required(ErrorMessage = "Rellena este campo")]
        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres")]
        public string Correo { get; set; }


        [Required(ErrorMessage = "Rellena este campo")]
        public string Tipo { get; set; }


        [Required(ErrorMessage = "Rellena este campo")]
        [MaxLength(16,ErrorMessage = "Solo puede tener 16 caracteres como máximo")]
        [MinLength(8,ErrorMessage ="La contraseña debe tener al menos 8 caracteres")]
        public string Password { get; set; }

    }
}
