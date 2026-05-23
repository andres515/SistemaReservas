using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class Alojamiento
    {
        [Key]
        public int IdAlojamiento { get; set; }

        [Required]
        public int IdSede { get; set; }

        [Required]
        public int IdTipoAlojamiento { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public int CapacidadMinima { get; set; } = 1;

        [Required]
        public int CapacidadMaxima { get; set; }

        [Required]
        public int CantidadHabitaciones { get; set; } = 1;

        [Required]
        public bool TieneBano { get; set; } = false;

        [Required]
        public bool TieneCocina { get; set; } = false;

        [Required]
        public bool TieneTV { get; set; } = false;

        [Required]
        public bool TieneNevera { get; set; } = false;

        [Required]
        public bool TieneTerraza { get; set; } = false;

        [Required]
        public bool TieneParqueadero { get; set; } = false;

        [Required]
        public bool EsNuevo { get; set; } = false;

        [Required]
        public bool Activo { get; set; } = true;

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        [ForeignKey(nameof(IdSede))]
        public Sede? Sede { get; set; }

        [ForeignKey(nameof(IdTipoAlojamiento))]
        public TipoAlojamiento? TipoAlojamiento { get; set; }

        public ICollection<HabitacionesAlojamiento> HabitacionesAlojamiento { get; set; } = new List<HabitacionesAlojamiento>();

        public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();

        public ICollection<BloqueoAlojamiento> BloqueosAlojamiento { get; set; } = new List<BloqueoAlojamiento>();

        public ICollection<ReservaDetalle> ReservaDetalles { get; set; } = new List<ReservaDetalle>();

    }
}
