namespace SistemaReservas.Models.ViewModel
{
    public class ReservaFiltroViewModel
    {
        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public int NumeroPersonas { get; set; }

        public int? IdSede { get; set; }

        public int? IdTipoAlojamiento { get; set; }

        public List<HabitacionDisponibleViewModel>? Resultados { get; set; }
    }
}