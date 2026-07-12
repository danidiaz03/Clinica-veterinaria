using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    [Table("TipoMascota")]
    public class TipoMascota
    {
        [Column("TiposMascota")]
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string TiposMascota { get; set; }
    }
}
