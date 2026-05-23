using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class Reserva
    {

        [Key]
        public int IdReserva { get; set; }

        [Required]
        [StringLength(450)]
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        public DateTime FechaReserva { get; set; } = DateTime.Now;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public int CantidadPersonas { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoReserva { get; set; } = "PENDIENTE";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorCalculado { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorPagado { get; set; } = 0;

        [StringLength(500)]
        public string? Observaciones { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public User? Usuario { get; set; }

        public ICollection<ReservaDetalle> ReservaDetalles { get; set; } = new List<ReservaDetalle>();

        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    }
}
