using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class CrearCliente
    {

       
        [Required(ErrorMessage = "Nombre no puede estar vacío")]
        [MaxLength(50)]
        public string Nombre { get; set; }

    
        [Required(ErrorMessage = "Telefono no puede estar vacío")]
        [StringLength(9)]
        [MinLength(9, ErrorMessage = "Formato no válido")]
        public string Telefono { get; set; }

 
        [Required(ErrorMessage = "DNI no puede estar vacío")]
        [StringLength(9)]
        [RegularExpression(@"^[0-9]{8}[A-Z]$", ErrorMessage = "DNI inválido")]
        public string DNI { get; set; }

        [Column("Direccion")]
        [MaxLength(100)]
        public string Direccion { get; set; }

    }
}
