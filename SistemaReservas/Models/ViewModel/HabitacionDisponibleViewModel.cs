using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservas.Models.ViewModel
{
    public class HabitacionDisponibleViewModel
    {
        public int IdAlojamiento { get; set; }

        public string NombreAlojamiento { get; set; }

        public int IdSede { get; set; }

        public string NombreSede { get; set; }

        public int IdTipoAlojamiento { get; set; }

        public string NombreTipoAlojamiento { get; set; }

        public int CapacidadMinima { get; set; }

        public int CapacidadMaxima { get; set; }

        public int CantidadHabitaciones { get; set; }

        public bool TieneBano { get; set; }

        public bool TieneCocina { get; set; }

        public bool TieneTV { get; set; }

        public bool TieneNevera { get; set; }

        public bool TieneTerraza { get; set; }

        public bool TieneParqueadero { get; set; }

        public bool EsNuevo { get; set; }

        public string? Descripcion { get; set; }
        [NotMapped]
        public decimal Tarifa { get; set; }
    }
}