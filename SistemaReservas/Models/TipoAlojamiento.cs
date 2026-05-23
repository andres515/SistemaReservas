using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Models
{
    public class TipoAlojamiento
    {
        [Key]
        public int IdTipoAlojamiento { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreTipoAlojamiento { get; set; } = string.Empty;

        public ICollection<Alojamiento> Alojamientos { get; set; } = new List<Alojamiento>();

        public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();

    }
}
