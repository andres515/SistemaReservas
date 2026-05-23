namespace SistemaReservas.Models.ViewModel
{
    public class AdministrarReservasViewModel
    {
        public int IdReserva { get; set; }

        public string? NombreUsuario { get; set; }

        public string? Email { get; set; }

        public DateOnly? FechaInicio { get; set; }

        public DateOnly? FechaFin { get; set; }

        public int? CantidadPersonas { get; set; }

        public decimal? ValorTotal { get; set; }

        public string? Estado { get; set; }

        public DateTime? FechaReserva { get; set; }
    }
}