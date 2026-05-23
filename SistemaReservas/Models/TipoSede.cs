using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Models
{
    public class TipoSede
    {

        [Key]
        public int IdTipoSede { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreTipoSede { get; set; } = string.Empty;

        public ICollection<Sede> Sedes { get; set; } = new List<Sede>();

    }
}
