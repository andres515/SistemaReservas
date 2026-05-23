namespace SistemaReservas.Models.ViewModel
{
    public class ConfirmarReservaViewModel
    {
        public int AlojamientoId { get; set; }

        public string NombreAlojamiento { get; set; }

        public string NombreSede { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public int NumeroPersonas { get; set; }

        public int TotalNoches { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Impuestos { get; set; }

        public decimal Total { get; set; }

        public string NombreCompleto { get; set; }

        public string Documento { get; set; }

        public string Correo { get; set; }

        public string Telefono { get; set; }

        public string Observaciones { get; set; }

        public string MetodoPago { get; set; }
        public int IdSede { get; set; }

        public int CantidadHabitaciones { get; set; }
        public string Tipo { get; set; }

        public string Temporada { get; set; }

        public decimal TarifaBase { get; set; }

        public decimal ValorPersonasAdicionales { get; set; }
    }
}
