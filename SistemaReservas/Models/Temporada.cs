using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Models
{
    public class Temporada
    {
        [Key]
        public int IdTemporada { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public bool Activa { get; set; } = true;

        public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();

    }
}
