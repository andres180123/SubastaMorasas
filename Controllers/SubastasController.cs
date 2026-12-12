using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubastaMorasas.Data;
using SubastaMorasas.Models;
using Microsoft.AspNetCore.SignalR;
using SubastaMorasas.Hubs;
using Microsoft.AspNetCore.Authorization;

namespace SubastaMorasas.Controllers
{
    public class SubastasController : Controller
    {
        private readonly SubastaDbContext _context;
private readonly IHubContext<SubastaHub> _hubContext;
       public SubastasController(
    SubastaDbContext context,
    IHubContext<SubastaHub> hubContext)
{
    _context = context;
    _hubContext = hubContext;
}

        // GET: /Subastas
        public async Task<IActionResult> Index()
        {
            var subastas = await (
                from ds in _context.DetalleSubastas
                join p in _context.Productos
                    on ds.IdProducto equals p.IdProducto
                join s in _context.Subastas
                    on ds.IdSubasta equals s.IdSubasta
                select new SubastaProductoViewModel
                {
                    IdSubasta = s.IdSubasta,
                    IdProducto = p.IdProducto,
                    NombreProducto = p.Nombre,
                    Marca = p.Marca,
                    Categoria = p.Categoria,
                    PrecioBase = p.PrecioBase,
                    Cantidad = ds.Cantidad,
                    PrecioFinal = ds.PrecioFinal,

                    OfertaActual = _context.Ofertas
                        .Where(o => o.IdSubasta == s.IdSubasta)
                        .Select(o => (decimal?)o.Monto)
                        .Max() ?? p.PrecioBase
                }
            ).ToListAsync();

            return View(subastas);
        }

        // GET: /Subastas/Details/25
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalle = await _context.DetalleSubastas
                .FirstOrDefaultAsync(ds => ds.IdSubasta == id);

            if (detalle == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.IdProducto == detalle.IdProducto);

            if (producto == null)
            {
                return NotFound();
            }

            var ofertaActual = await _context.Ofertas
                .Where(o => o.IdSubasta == id)
                .Select(o => (decimal?)o.Monto)
                .MaxAsync();
               

            var ofertas = await _context.Ofertas
                .Where(o => o.IdSubasta == id)
                .OrderByDescending(o => o.Monto)
                .ToListAsync();

            foreach (var oferta in ofertas)
            {
                oferta.IdClienteNavigation =
                    await _context.Clientes
                        .FirstOrDefaultAsync(
                            c => c.IdCliente == oferta.IdCliente
                        )
                    ?? new Cliente();
            }

            var clientes = await _context.Clientes
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            var subasta = new SubastaProductoViewModel
            {
                IdSubasta = detalle.IdSubasta,
                IdProducto = producto.IdProducto,
                NombreProducto = producto.Nombre,
                Marca = producto.Marca,
                Categoria = producto.Categoria,
                PrecioBase = producto.PrecioBase,
                Cantidad = detalle.Cantidad,
                PrecioFinal = detalle.PrecioFinal,
                OfertaActual = ofertaActual ?? producto.PrecioBase,
                Ofertas = ofertas,
                Clientes = clientes
            };
            
  var correoUsuario = User.Identity?.Name;

ViewBag.MiClienteId = 0;

if (!string.IsNullOrEmpty(correoUsuario))
{
    ViewBag.MiClienteId = await _context.Clientes
        .Where(c => c.Correo == correoUsuario)
        .Select(c => c.IdCliente)
        .FirstOrDefaultAsync();
}

            return View(subasta);
        }

        // GET: /Subastas/Create
[Authorize(Roles = "Empleado,Administrador")]
public async Task<IActionResult> Create()
{
    ViewBag.Clientes = await _context.Clientes
        .OrderBy(c => c.Nombre)
        .ToListAsync();

    ViewBag.Empleados = await _context.Empleados
        .OrderBy(e => e.Nombre)
        .ToListAsync();

    ViewBag.Productos = await _context.Productos
        .OrderBy(p => p.Nombre)
        .ToListAsync();

    return View();
}

// POST: /Subastas/Create
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = "Empleado,Administrador")]
public async Task<IActionResult> Create(
    DateOnly Fecha,
    int IdCliente,
    int IdEmpleado,
    int IdProducto,
    int Cantidad,
    int? DuracionHoras)
{
    // Verificar cliente
    var cliente = await _context.Clientes
        .FirstOrDefaultAsync(c => c.IdCliente == IdCliente);

    if (cliente == null)
    {
        return NotFound("El cliente seleccionado no existe.");
    }

    // Verificar empleado
    var empleado = await _context.Empleados
        .FirstOrDefaultAsync(e => e.IdEmpleado == IdEmpleado);

    if (empleado == null)
    {
        return NotFound("El empleado seleccionado no existe.");
    }

    // Verificar producto
    var producto = await _context.Productos
        .FirstOrDefaultAsync(p => p.IdProducto == IdProducto);

    if (producto == null)
    {
        return NotFound("El producto seleccionado no existe.");
    }

    // Verificar cantidad
    if (Cantidad <= 0)
    {
        return BadRequest("La cantidad debe ser mayor que cero.");
    }

    // Si no se especifica duración, usamos 24 horas
    int horas = DuracionHoras ?? 24;

    if (horas <= 0)
    {
        return BadRequest("La duración de la subasta debe ser mayor que cero.");
    }

    // Calcular fecha y hora de finalización
    DateTime fechaFin = DateTime.Now.AddHours(horas);

    // Crear la subasta
    var subasta = new Subasta
    {
        Fecha = Fecha,
        IdCliente = IdCliente,
        IdEmpleado = IdEmpleado,
        Total = producto.PrecioBase * Cantidad,
        FechaFin = fechaFin
    };

    _context.Subastas.Add(subasta);

    // Guardamos primero para obtener el IdSubasta
    await _context.SaveChangesAsync();

    // Crear el detalle de la subasta
    var detalle = new DetalleSubasta
    {
        IdSubasta = subasta.IdSubasta,
        IdProducto = IdProducto,
        Cantidad = Cantidad,
        PrecioFinal = producto.PrecioBase
    };

    _context.DetalleSubastas.Add(detalle);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

        // POST: /Subastas/Ofertar
// POST: /Subastas/Ofertar
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = "Cliente")]
public async Task<IActionResult> Ofertar(
    int idSubasta,
    decimal monto)
{
    var subasta = await _context.Subastas
        .FirstOrDefaultAsync(s => s.IdSubasta == idSubasta);

    if (subasta == null)
    {
        return NotFound();
    }
    var correoUsuario = User.Identity?.Name;

var cliente = await _context.Clientes
    .FirstOrDefaultAsync(c => c.Correo == correoUsuario);

if (cliente == null)
{
    return Unauthorized();
}

var idCliente = cliente.IdCliente;

    // Buscar la oferta más alta actual
    var ofertaActual = await _context.Ofertas
        .Where(o => o.IdSubasta == idSubasta)
        .Select(o => (decimal?)o.Monto)
        .MaxAsync() ?? 0;

    // Buscar quién tenía la oferta más alta antes de la nueva oferta
    var ofertaAnterior = await _context.Ofertas
        .Where(o => o.IdSubasta == idSubasta)
        .OrderByDescending(o => o.Monto)
        .FirstOrDefaultAsync();

    // Si la nueva oferta no supera la actual
    if (monto <= ofertaActual)
{
    TempData["Error"] =
        $"La oferta debe ser mayor a ${ofertaActual:N0}.";

    return RedirectToAction(
        nameof(Details),
        new { id = idSubasta }
    );
}


    // Crear la nueva oferta
    var oferta = new Oferta
    {
        IdSubasta = idSubasta,
        IdCliente = idCliente,
        Monto = monto,
        FechaOferta = DateTime.Now
    };

    _context.Ofertas.Add(oferta);

    await _context.SaveChangesAsync();

    // Avisar en tiempo real a los usuarios de esta subasta
   // Avisar en tiempo real a los usuarios de esta subasta
await _hubContext.Clients
    .Group($"subasta-{idSubasta}")
    .SendAsync(
        "NuevaOferta",
        monto,
        idCliente,
        ofertaAnterior?.IdCliente,
        cliente.Nombre,
        cliente.Apellido
    );

    TempData["Mensaje"] =
        $"¡Oferta registrada por ${monto:N0}!";

    return RedirectToAction(
        nameof(Details),
        new { id = idSubasta }
    );
}
    
    // POST: /Subastas/AsignarGanador
[HttpPost]
[Authorize(Roles = "Administrador")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AsignarGanador(int idSubasta, int idClienteGanador)
{
    var subasta = await _context.Subastas
        .FirstOrDefaultAsync(s => s.IdSubasta == idSubasta);

    if (subasta == null)
    {
        return NotFound("La subasta no existe.");
    }

    var cliente = await _context.Clientes
        .FirstOrDefaultAsync(c => c.IdCliente == idClienteGanador);

    if (cliente == null)
    {
        return NotFound("El cliente seleccionado no existe.");
    }

    subasta.IdClienteGanador = idClienteGanador;

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Details), new { id = idSubasta });
}
    }
}