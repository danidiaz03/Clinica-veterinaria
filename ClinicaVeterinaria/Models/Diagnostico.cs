using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
   [Table("Diagnosticos")]
    public class Diagnostico
    {
        [Column("IdDiagnostico")]
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDiagnostico { get; set; }

        [Column("IdCita")]
        [Required]
        public int IdCita { get; set; }

        [Column("IdEmpleado")]
        [Required]
        public int IdEmpleado { get; set; }

        [Column("Descripcion")]
        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
        public string Descripcion { get; set; }

        [Column("Tratamiento")]
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
        public string? Tratamiento { get; set; }

        [Column("FechaCreacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

    }
}
 