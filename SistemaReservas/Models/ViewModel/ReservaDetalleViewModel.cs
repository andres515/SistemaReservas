namespace SistemaReservas.Models.ViewModel
{
    public class ReservaDetalleViewModel
    {
        public int IdAlojamiento { get; set; }

        public int CantidadNoches { get; set; }

        public decimal ValorNoche { get; set; }

        public decimal ValorSubtotal { get; set; }
    }
}
