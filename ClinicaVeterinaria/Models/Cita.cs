using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    [Table("Citas")]
    public class Cita
    {
        [Column("IdCita")]
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCita { get; set; }

        [Column("IdMascota")]
        [Required]
        public int IdMascota { get; set; }

        [Column("IdEmple")]
        [Required]
        public int IdEmple { get; set; }

        [Column("Fecha_Cita")]
        [Required]
        public DateTime FechaCita { get; set; }

        [Column("Motivo")]
        [StringLength(200)]
        public string Motivo { get; set; }

        [Column("Observaciones")]
        public string? Observaciones { get; set; }

        [Column("Completada")]
        public bool Completada { get; set; } = false;

        [Column("CreadaEn")]
        public DateTime? CreadaEn { get; set; } = DateTime.Now;


    }
}
