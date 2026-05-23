using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class HabitacionesAlojamiento
    {

        [Key]
        public int IdHabitacionAlojamiento { get; set; }

        [Required]
        public int IdAlojamiento { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public int CantidadCamasSencillas { get; set; } = 0;

        [Required]
        public int CantidadCamasDobles { get; set; } = 0;

        [Required]
        public int CantidadCamarotes { get; set; } = 0;

        [Required]
        public int CantidadSofaCama { get; set; } = 0;

        [Required]
        public int CantidadCamasAuxiliares { get; set; } = 0;

        [Required]
        public bool TieneBanoPrivado { get; set; } = false;

        [ForeignKey(nameof(IdAlojamiento))]
        public Alojamiento? Alojamiento { get; set; }

    }
}
