using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class Pago
    {

        [Key]
        public int IdPago { get; set; }

        [Required]
        public int IdReserva { get; set; }

        [Required]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorPagado { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string EstadoPago { get; set; } = string.Empty;
        // Valores sugeridos:
        // PENDIENTE
        // APROBADO
        // RECHAZADO
        // ANULADO

        [StringLength(100)]
        public string? ReferenciaPago { get; set; }

        [ForeignKey(nameof(IdReserva))]
        public Reserva? Reserva { get; set; }

    }
}
