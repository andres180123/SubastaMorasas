using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubastaMorasas.Data;

namespace SubastaMorasas.Controllers
{
    public class HomeController : Controller
    {
        private readonly SubastaDbContext _context;

        public HomeController(SubastaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _context.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                consulta = consulta.Where(p =>
                    p.Nombre.Contains(buscar) ||
                    (p.Marca != null && p.Marca.Contains(buscar)) ||
                    (p.Categoria != null && p.Categoria.Contains(buscar)));
            }

            var productos = await consulta
                .OrderByDescending(p => p.IdProducto)
                .Take(6)
                .ToListAsync();

            ViewBag.Buscar = buscar;

            return View(productos);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}