using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;
namespace TiendaApp.Controllers;

// PRINCIPIO SOLID - Inversión de Dependencias (DIP):
// El controlador no crea una instancia directa de ApplicationDbContext con 'new',
// sino que la recibe inyectada por el constructor. Esto reduce el acoplamiento
// y facilita las pruebas o el cambio de motor de base de datos en el futuro.

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context) => _context = context;
    // READ: Obtener lista (Usamos Async para escalabilidad)
    public async Task<IActionResult> Index()
    {
        // LINQ: AsNoTracking mejora rendimiento en solo lectura (Código Limpio)
        var productos = await _context.Productos.AsNoTracking().ToListAsync();
        return View(productos);
    }
    // CREATE: Vista
    public IActionResult Create() => View();
    // CREATE: Proceso POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(producto);
    }
}