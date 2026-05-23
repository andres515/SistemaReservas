using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class BloqueoAlojamiento
    {
        [Key]
        public int IdBloqueo { get; set; }

        [Required]
        public int IdAlojamiento { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [StringLength(200)]
        public string? Motivo { get; set; }

        [Required]
        public bool Activo { get; set; } = true;

        [ForeignKey(nameof(IdAlojamiento))]
        public Alojamiento? Alojamiento { get; set; }

    }
}
