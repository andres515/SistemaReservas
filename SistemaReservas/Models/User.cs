using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace SistemaReservas.Models
{
    public class User: IdentityUser
    {
        [StringLength(100)]
        [Required]
        public string? Nombre { get; set; }

        [StringLength(100)]
        [Required]
        public string? Apellido { get; set; }

        public ICollection<Reserva> Reservas { get; set; }
        = new List<Reserva>();
    }
}
