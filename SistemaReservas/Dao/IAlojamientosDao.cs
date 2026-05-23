using SistemaReservas.Models;
using SistemaReservas.Models.ViewModel;

namespace SistemaReservas.Dao
{
    public interface IAlojamientosDao
    {
        Task<ConfirmarReservaViewModel> CalcularTarifaReserva(ConfirmarReservaViewModel modelo);

        //Task<Alojamiento> ConsultaAlojamientoPorId(int alojamientoId);
        Task<List<HabitacionDisponibleViewModel>> ConsultarHabitacionesDisponibles(ReservaFiltroViewModel reservaFiltroViewModel);

       
       

       
    }
}
