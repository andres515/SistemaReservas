using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class ReservaDetalle
    {

        [Key]
        public int IdReservaDetalle { get; set; }

        [Required]
        public int IdReserva { get; set; }

        [Required]
        public int IdAlojamiento { get; set; }

        [Required]
        public int CantidadNoches { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorNoche { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorSubtotal { get; set; }

        [ForeignKey(nameof(IdReserva))]
        public Reserva? Reserva { get; set; }

        [ForeignKey(nameof(IdAlojamiento))]
        public Alojamiento? Alojamiento { get; set; }

    }
}
