using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    [Table("Mascotas")]
    public class Mascota
    {
        [Column("IdMascota")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMascota { get; set; }

        [Column("IdCliente")]
        [Required]
        public int IdCliente { get; set; }

        [Column("Nombre")]
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
        public string Nombre { get; set; }

        [Column("TipoMascota")]
        [Required(ErrorMessage = "El campo Tipo de mascota es obligatorio.")]
        public string Tipo { get; set; }


        [Column("FechaNacimiento")]
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date, ErrorMessage = "El formato de fecha no es válido. Usa el formato dd/mm/yyyy.")]
        public DateTime? FechaNacimiento { get; set; }

        [Column("Peso")]
        [Required(ErrorMessage = "El campo Peso es obligatorio.")]
        [Range(0.1, 1000, ErrorMessage = "El peso debe estar entre 0.1 y 1000 kg.")]
        public decimal Peso { get; set; }

        [Column("Sexo")]
        [Required(ErrorMessage = "El campo Sexo es obligatorio.")]
        [RegularExpression("^[MH]$", ErrorMessage = "El sexo debe ser 'M' (Macho) o 'H' (Hembra).")]
        public char Sexo { get; set; }
    }
}
