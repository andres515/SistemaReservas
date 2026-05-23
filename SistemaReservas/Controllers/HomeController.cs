using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaReservas.Dao;
using SistemaReservas.Models;
using SistemaReservas.Models.ViewModel;

using System.Diagnostics;

namespace SistemaReservas.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAlojamientosDao dao;
    

        public HomeController(
            ILogger<HomeController> logger,
            IAlojamientosDao dao)
        {
            _logger = logger;
            this.dao = dao;
           
        }

        public IActionResult Index()
        {
            return View();
        }

        // =========================================
        // GET RESERVAS
        // =========================================
        [HttpGet]
        public IActionResult Reservas()
        {
            return View(new ReservaFiltroViewModel());
        }

        // =========================================
        // POST RESERVAS
        // =========================================
        [HttpPost]
        public async Task<IActionResult> Alojamientos(ReservaFiltroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var habitaciones = await dao.ConsultarHabitacionesDisponibles(modelo);

            modelo.Resultados = habitaciones;

            return View(modelo);
        }

        // =========================================
        // ERROR
        // =========================================
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}