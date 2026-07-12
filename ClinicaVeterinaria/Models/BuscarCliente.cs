using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class BuscarCliente
    {
        [StringLength(9)]
        [RegularExpression(@"^[0-9]{8}[A-Z]$", ErrorMessage = "DNI inválido")]
        public string? DNI { get; set; }
    }
}
