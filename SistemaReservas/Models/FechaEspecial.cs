using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Models
{
    public class FechaEspecial
    {
        [Key]
        public int IdFechaEspecial { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoFechaEspecial { get; set; } = string.Empty;
        // Valores sugeridos:
        // FESTIVO
        // SEMANA_ESCOLAR

        [StringLength(200)]
        public string? Descripcion { get; set; }

    }
}
