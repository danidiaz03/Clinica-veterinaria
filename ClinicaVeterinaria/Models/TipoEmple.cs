using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    [Table("TipoEmple")]
    public class TipoEmple
    {
        [Column("Tipo")]
        [Key]
        [Required]
        public string tipo {  get; set; }
    }
}
