using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models
{
    public class Sede
    {
        [Key]
        public int IdSede { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Ciudad { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        public int IdTipoSede { get; set; }

        [Required]
        public bool Activa { get; set; } = true;

        [ForeignKey(nameof(IdTipoSede))]
        public TipoSede? TipoSede { get; set; }

        public ICollection<Alojamiento> Alojamientos { get; set; } = new List<Alojamiento>();

        public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();

    }
}
