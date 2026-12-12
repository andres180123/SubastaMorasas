using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubastaMorasas.Data;
using Microsoft.AspNetCore.Authorization;
using SubastaMorasas.Models;
namespace SubastaMorasas.Controllers

{
    
    public class ProductosController : Controller
    {
        private readonly SubastaDbContext _context;

        public ProductosController(SubastaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .OrderByDescending(p => p.IdProducto)
                .ToListAsync();

            return View(productos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // GET: /Productos/Create
[Authorize(Roles = "Empleado,Administrador")]
public IActionResult Create()
{
    return View();
}
// POST: /Productos/Create
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = "Empleado,Administrador")]
public async Task<IActionResult> Create(Producto producto)
{
    if (!ModelState.IsValid)
    {
        return View(producto);
    }

    _context.Productos.Add(producto);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

// ==========================================
// GET: /Productos/Edit/5
// ==========================================
[Authorize(Roles = "Empleado,Administrador")]
public async Task<IActionResult> Edit(int? id)
{
    if (id == null)
    {
        return NotFound();
    }

    var producto = await _context.Productos
        .FirstOrDefaultAsync(p => p.IdProducto == id);

    if (producto == null)
    {
        return NotFound();
    }

    return View(producto);
}
// POST: /Productos/Edit/5
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = "Empleado,Administrador")]
public async Task<IActionResult> Edit(int id, Producto producto)
{
    if (id != producto.IdProducto)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        return View(producto);
    }

    _context.Productos.Update(producto);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
// POST: /Productos/Delete/5
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = "Administrador")]
public async Task<IActionResult> Delete(int id)
{
    var producto = await _context.Productos
        .FirstOrDefaultAsync(p => p.IdProducto == id);

    if (producto == null)
    {
        return NotFound();
    }

    _context.Productos.Remove(producto);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
    }
}