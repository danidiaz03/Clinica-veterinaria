using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Column("IdCliente")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required]
        public int IdCliente { get; set; }

        [Column("Nombre")]
        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [Column("Telefono")]
        [Required]
        [StringLength(9)]
        [MinLength(9)]
        public string Telefono { get; set; }

        [Column("DNI")]
        [Required]
        [StringLength(9)]
        [MinLength(9)]
        [RegularExpression(@"^\d{8}[A-HJ-NP-TV-Z]$", ErrorMessage = "El formato del DNI no es válido.")]
        public string DNI { get; set; }

        [Column("Fecha_Alta")]
        public DateTime Fecha_Alta { get; set; }

        [Column("Direccion")]
        [MaxLength(100)]
        public string Direccion { get; set; }
    }
}
