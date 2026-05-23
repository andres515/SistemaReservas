using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaReservas.Models;
using SistemaReservas.Models.ViewModel;
using SistemaReservas.Servicios;

namespace SistemaReservas.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly ReservasDbContext context;
        private readonly EmailService emailService;

        public UsuariosController(UserManager<User> userManager,
            SignInManager<User> signInManager,ReservasDbContext context, EmailService emailService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.context = context;
            this.emailService = emailService;
        }
        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            {

            }

            var usuario = new User()
            {
                Email = modelo.Email,
                UserName = modelo.Email,
                Nombre = modelo.Nombre,
                Apellido = modelo.Apellido
            };
            var resultado = await userManager.CreateAsync(usuario, password: modelo.Password);

            if (resultado.Succeeded)
            {
                await signInManager.SignInAsync(usuario, isPersistent: true);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(modelo);
            }

        }

        [AllowAnonymous]
        public IActionResult login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }


            var resultado = await signInManager.PasswordSignInAsync(modelo.Email, modelo.Password, modelo.Recuerdame, lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Nombre de usuario o password incorrecto.");
                return View(modelo);
            }
        }
        /* =========================================
           RECUPERAR PASSWORD
        ========================================= */

        [AllowAnonymous]
        public IActionResult RecuperarPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> RecuperarPassword(
            RecuperarPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario =
                await userManager.FindByEmailAsync(
                    modelo.Email);

            if (usuario == null)
            {
                return RedirectToAction("Login");
            }

            var token =
                await userManager
                    .GeneratePasswordResetTokenAsync(usuario);

            var link = Url.Action(
                "ResetPassword",
                "Usuarios",
                new
                {
                    token = token,
                    email = usuario.Email
                },
                Request.Scheme);

            var mensaje = $@"
                <h2>Recuperación de contraseña</h2>
                <p>Hola {usuario.Nombre}</p>
                <p>Haz clic en el siguiente enlace:</p>
                <a href='{link}'>
                    Restablecer contraseña
                </a>";

            await emailService.EnviarCorreo(
                usuario.Email,
                "Recuperación de contraseña",
                mensaje);

            TempData["Success"] =
                "Se envió un correo de recuperación.";

            return RedirectToAction("Login");
        }

        /* =========================================
           RESET PASSWORD
        ========================================= */

        [AllowAnonymous]
        public IActionResult ResetPassword(
            string token,
            string email)
        {
            var modelo =
                new ResetPasswordViewModel
                {
                    Token = token,
                    Email = email
                };

            return View(modelo);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario =
                await userManager.FindByEmailAsync(
                    modelo.Email);

            if (usuario == null)
            {
                return RedirectToAction("Login");
            }

            var resultado =
                await userManager.ResetPasswordAsync(
                    usuario,
                    modelo.Token,
                    modelo.Password);

            if (resultado.Succeeded)
            {
                TempData["Success"] =
                    "Contraseña actualizada correctamente.";

                return RedirectToAction("Login");
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(modelo);
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return   RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public async Task<IActionResult> Listado(string mensaje = null)
        {
            var usuarios = await context.Users.Select(u=> new UsuarioViewModel
            {
                Email = u.Email
            }).ToListAsync();

            var modelo = new UsuariosListadoViewModel();
            modelo.Usuarios= usuarios;
            modelo.mensaje= mensaje;
            return View(modelo);
        }
        [HttpPost]
        public async Task<IActionResult>HacerAdmin(string email)
        {
            var usuario = await context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();

            if(usuario is null)
            {
                return NotFound();
            }

            await userManager.AddToRoleAsync(usuario, Constantes.RolAdmin);
            return RedirectToAction("Listado", routeValues: new { mensaje = "Rol asignado correctamente a " + email });
        }

        [HttpPost]
        public async Task<IActionResult> RemoverAdmin(string email)
        {
            var usuario = await context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();

            if (usuario is null)
            {
                return NotFound();
            }

            await userManager.RemoveFromRoleAsync(usuario, Constantes.RolAdmin);
            return RedirectToAction("Listado", routeValues: new { mensaje = "Rol Removido correctamente a " + email });
        }
    }
}
