using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    [Table("Empleado")]
    public class Empleado
    {
        [Column("IdEmple")]
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEmple { get; set; }

        [Column("Nombre")]
        [Required]
        [MaxLength(50,ErrorMessage ="Solo se permiten 50 caracteres como mucho")]
        public string Nombre { get; set; }

        [Column("Telefono")]
        [Required]
        [StringLength(9,ErrorMessage = "El teléfono tiene que tener 9 dígitos")]
        public string telefono { get; set; }

        [Column("DNI")]
        [Required]
        [StringLength(9, ErrorMessage = "Longitud errónea")]
        public string DNI { get; set; }


        [Column("Correo")]
        [Required(ErrorMessage = "Rellena este campo")]
        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres")]
        public string Correo { get; set; }

        [Column("Tipo")]
        [Required]
        public string Tipo { get; set; }

        [Column("Password")]
        [Required]
        [MaxLength(16)]
        public byte[] Password { get; set; }

        [Column("Salt")]
        public string Salt { get; set; }

    }
}
