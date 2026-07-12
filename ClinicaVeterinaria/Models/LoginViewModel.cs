using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class LoginViewModel
    {

        
        [Required(ErrorMessage = "Introduce un DNI")]
        [StringLength(9,ErrorMessage =" Longitud")]
        [MinLength(9,ErrorMessage = "FORMATO NO VÁLIDO")]
        public string DNI { get; set; }
        
        [Required]
        public string Password { get; set; }
    }
}
