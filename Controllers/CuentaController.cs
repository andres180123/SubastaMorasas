
using Microsoft.AspNetCore.Authentication;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubastaMorasas.Data;
using SubastaMorasas.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace SubastaMorasas.Controllers
{
    public class CuentaController : Controller
    {
        private readonly SubastaDbContext _context;

        public CuentaController(SubastaDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET: /Cuenta/Login
        // ============================================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        // ============================================
        // POST: /Cuenta/Login
        // ============================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string correo,
            string password)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error =
                    "Debe ingresar el correo y la contraseña.";

                return View();
            }


            // Buscar usuario en la base de datos
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Correo == correo &&
                    u.Password == password);


            // Usuario no encontrado
            if (usuario == null)
            {
                ViewBag.Error =
                    "Correo o contraseña incorrectos.";

                return View();
            }


            // ============================================
            // CREAR INFORMACIÓN DEL USUARIO
            // ============================================

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.Name,
                    usuario.Correo
                ),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol
                )
            };


            // Crear identidad
            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );


            // Propiedades de la sesión
            var propiedades = new AuthenticationProperties
            {
                IsPersistent = true
            };


            // ============================================
            // INICIAR SESIÓN
            // ============================================

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                propiedades
            );


            // Regresar al inicio
            return RedirectToAction(
                "Index",
                "Home"
            );
        }


        // ============================================
        // POST: /Cuenta/Logout
        // ============================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(
                "Index",
                "Home"
            );
        }
// ============================================
// ACCESO DENEGADO
// ============================================

[HttpGet]
public IActionResult AccesoDenegado()
{
    return View();
}

// ============================================
// MIS OFERTAS
// ============================================

[HttpGet]
[Authorize(Roles = "Cliente")]
public async Task<IActionResult> MisOfertas()
{
    // Obtener el correo del usuario que inició sesión
    var correo = User.Identity?.Name;

    if (string.IsNullOrEmpty(correo))
    {
        return RedirectToAction("Login");
    }

    // Buscar el cliente usando el correo
    var cliente = await _context.Clientes
        .FirstOrDefaultAsync(c => c.Correo == correo);

    if (cliente == null)
    {
        return NotFound("No se encontró el cliente.");
    }

    // Buscar únicamente las ofertas de este cliente
    var ofertas = await _context.Ofertas
        .Where(o => o.IdCliente == cliente.IdCliente)
        .Include(o => o.IdSubastaNavigation)
        .OrderByDescending(o => o.FechaOferta)
        .ToListAsync();

    return View(ofertas);
}

    }
}