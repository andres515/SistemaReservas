using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaReservas.Dao;
using SistemaReservas.Models;
using SistemaReservas.Models.ViewModel;

namespace SistemaReservas.Controllers
{
    [Authorize]
    public class ReservasController : Controller
    {
        private readonly IAlojamientosDao dao;
        private readonly ReservasDbContext context;
        private readonly UserManager<User> userManager;

        public ReservasController(
            IAlojamientosDao dao,
            ReservasDbContext context,
            UserManager<User> userManager)
        {
            this.dao = dao;
            this.context = context;
            this.userManager = userManager;
        }

     
        // INDEX
        
        public IActionResult Index()
        {
            return View(new ReservaFiltroViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Crear(
           int alojamientoId,
    DateTime fechaInicio,
    DateTime fechaFin,
    int numeroPersonas)
        {
            var usuario = await userManager.GetUserAsync(User);

            var modelo = new ConfirmarReservaViewModel
            {
                AlojamientoId = alojamientoId,

                FechaInicio = fechaInicio,

                FechaFin = fechaFin,

                NumeroPersonas = numeroPersonas,

                CantidadHabitaciones = 1,

                NombreCompleto =
                    $"{usuario.Nombre} {usuario.Apellido}",

                Correo = usuario.Email,

                Telefono = usuario.PhoneNumber
            };

            modelo = await dao.CalcularTarifaReserva(modelo);

            // VOLVER A ASIGNAR
            modelo.NombreCompleto =
                $"{usuario.Nombre} {usuario.Apellido}";

            modelo.Correo = usuario.Email;

            modelo.Telefono = usuario.PhoneNumber;

            return View(modelo);
        
        }

        [HttpPost]
        public async Task<IActionResult> Index(
            ReservaFiltroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var habitaciones =
                await dao.ConsultarHabitacionesDisponibles(modelo);

            modelo.Resultados = habitaciones;

            return View(modelo);
        }


        public async Task<IActionResult> MisReservas()
        {
            var usuario = await userManager.GetUserAsync(User);

            var reservas = await context.Reservas
                .Where(r => r.UsuarioId == usuario.Id)
                .OrderByDescending(r => r.FechaReserva)
                .Select(r => new MisReservasViewModel
                {
                    IdReserva = r.IdReserva,
                    FechaReserva = r.FechaReserva,
                    FechaInicio = r.FechaInicio,
                    FechaFin = r.FechaFin,
                    CantidadPersonas = r.CantidadPersonas,

                    // CAMPOS DE LA TABLA RESERVAS
                    Estado = r.EstadoReserva,
                    ValorTotal = r.ValorCalculado,

                    // DETALLE DE LA RESERVA
                    Detalles = r.ReservaDetalles.Select(d => new ReservaDetalleViewModel
                    {
                        IdAlojamiento = d.IdAlojamiento,
                        CantidadNoches = d.CantidadNoches,
                        ValorNoche = d.ValorNoche,
                        ValorSubtotal = d.ValorSubtotal
                    }).ToList()
                })
                .ToListAsync();
          

            return View(reservas);
        }




        //
        // CANCELAR RESERVA
        //

        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            var usuario = await userManager.GetUserAsync(User);

            var reserva = await context.Reservas
                .FirstOrDefaultAsync(r =>
                    r.IdReserva == id &&
                    r.UsuarioId == usuario.Id);

            if (reserva == null)
            {
                return NotFound();
            }

            reserva.EstadoReserva = "Cancelada";

            await context.SaveChangesAsync();

            TempData["Success"] = "Reserva cancelada correctamente";

            return RedirectToAction(nameof(MisReservas));
        }
        [HttpPost]
        public async Task<IActionResult> ConfirmarPago(
    ConfirmarReservaViewModel modelo)
        {
            var usuario = await userManager.GetUserAsync(User);

            // CREAR RESERVA
            var reserva = new Reserva
            {
                UsuarioId = usuario.Id,
                FechaReserva = DateTime.Now,
                FechaInicio = modelo.FechaInicio,
                FechaFin = modelo.FechaFin,
                CantidadPersonas = modelo.NumeroPersonas,
                EstadoReserva = "CONFIRMADA",
                ValorCalculado = modelo.Total,
                ValorPagado = modelo.Total,
                Observaciones = modelo.Observaciones
            };

            context.Reservas.Add(reserva);

            await context.SaveChangesAsync();

            // CALCULAR NOCHES
            int noches =
                (modelo.FechaFin - modelo.FechaInicio).Days;

            // CREAR DETALLE
            var detalle = new ReservaDetalle
            {
                IdReserva = reserva.IdReserva,
                IdAlojamiento = modelo.AlojamientoId,
                CantidadNoches = noches,
                ValorNoche = modelo.Subtotal / noches,
                ValorSubtotal = modelo.Subtotal
            };

            context.ReservaDetalle.Add(detalle);

            // CREAR PAGO
            var pago = new Pago
            {
                IdReserva = reserva.IdReserva,
                FechaPago = DateTime.Now,
                ValorPagado = modelo.Total,
                MetodoPago = modelo.MetodoPago,
                EstadoPago = "PAGADO",
                ReferenciaPago = Guid.NewGuid().ToString()
            };

            context.Pagos.Add(pago);

            await context.SaveChangesAsync();

            TempData["Success"] =
                "Reserva creada correctamente";

            return RedirectToAction("MisReservas");
        }

        [HttpGet]
        public async Task<IActionResult> AdministrarReservas()
        {
            var reservas =
                await context.Reservas
                .Join(
                    context.Users,
                    reserva => reserva.UsuarioId,
                    usuario => usuario.Id,
                    (reserva, usuario) => new AdministrarReservasViewModel
                    {
                        IdReserva = reserva.IdReserva,

                        NombreUsuario =
                            usuario.Nombre + " " + usuario.Apellido,

                        Email = usuario.Email,

                        FechaInicio = DateOnly.FromDateTime(reserva.FechaInicio),

                        FechaFin = DateOnly.FromDateTime(reserva.FechaFin),

                        CantidadPersonas =
                            reserva.CantidadPersonas,

                        ValorTotal =
                            reserva.ValorCalculado,

                        Estado =
                            reserva.EstadoReserva,

                        FechaReserva =
                            reserva.FechaReserva
                    })
                .OrderByDescending(x => x.FechaReserva)
                .ToListAsync();

            return View(reservas);
        }


    }


}