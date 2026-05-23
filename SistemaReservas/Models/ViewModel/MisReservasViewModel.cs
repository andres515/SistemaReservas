namespace SistemaReservas.Models.ViewModel
{
    public class MisReservasViewModel
    {
        public int IdReserva { get; set; }

        public DateTime FechaReserva { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public int CantidadPersonas { get; set; }

        public decimal ValorTotal { get; set; }

        public string Estado { get; set; }

        public List<ReservaDetalleViewModel> Detalles { get; set; }
    }
}