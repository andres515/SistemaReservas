using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class Tarifa
    {

        [Key]
        public int IdTarifa { get; set; }

        public int? IdTemporada { get; set; }

        public int? IdSede { get; set; }

        public int? IdAlojamiento { get; set; }

        public int? IdTipoAlojamiento { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoCobro { get; set; } = string.Empty;
        // Valores sugeridos:
        // ALOJAMIENTO_NOCHE
        // PERSONA_ADICIONAL
        // VISITA_DIA
        // SERVICIO

        public int? PersonasMin { get; set; }

        public int? PersonasMax { get; set; }

        public int? CantidadHabitacionesMin { get; set; }

        public int? CantidadHabitacionesMax { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Valor { get; set; }

        [Required]
        public bool AplicaLunes { get; set; } = true;

        [Required]
        public bool AplicaMartes { get; set; } = true;

        [Required]
        public bool AplicaMiercoles { get; set; } = true;

        [Required]
        public bool AplicaJueves { get; set; } = true;

        [Required]
        public bool AplicaViernes { get; set; } = true;

        [Required]
        public bool AplicaSabado { get; set; } = true;

        [Required]
        public bool AplicaDomingo { get; set; } = true;

        [Required]
        public bool ExcluyeFestivos { get; set; } = false;

        [Required]
        public bool ExcluyeSemanaEscolar { get; set; } = false;

        [StringLength(200)]
        public string? Concepto { get; set; }

        [Required]
        public int Prioridad { get; set; } = 1;

        [Required]
        public bool Activa { get; set; } = true;

        [ForeignKey(nameof(IdTemporada))]
        public Temporada? Temporada { get; set; }

        [ForeignKey(nameof(IdSede))]
        public Sede? Sede { get; set; }

        [ForeignKey(nameof(IdAlojamiento))]
        public Alojamiento? Alojamiento { get; set; }

        [ForeignKey(nameof(IdTipoAlojamiento))]
        public TipoAlojamiento? TipoAlojamiento { get; set; }

    }
}
