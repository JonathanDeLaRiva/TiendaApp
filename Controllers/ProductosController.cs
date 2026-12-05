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
        var productos = await _context.Productos
            .AsNoTracking()
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();
        return View(productos);
    }

    // READ: Obtener detalles
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(producto => producto.Id == id);

        return producto is null ? NotFound() : View(producto);
    }

    // CREATE: Vista
    public IActionResult Create() => View();

    // CREATE: Proceso POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,Precio,Stock,FechaVencimiento")] Producto producto)
    {
        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        producto.FechaVencimiento = FechaVencimientoUtc(producto.FechaVencimiento);
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // EDIT: Vista
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);
        return producto is null ? NotFound() : View(producto);
    }
    // EDIT: Proceso POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Nombre,Precio,Stock,FechaVencimiento")] Producto producto)
    {
        producto.Id = id;
        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        var productoExistente = await _context.Productos.FindAsync(id);
        if (productoExistente is null)
        {
            return NotFound();
        }

        productoExistente.Nombre = producto.Nombre;
        productoExistente.Precio = producto.Precio;
        productoExistente.Stock = producto.Stock;
        productoExistente.FechaVencimiento = FechaVencimientoUtc(producto.FechaVencimiento);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ProductoExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // DELETE: Vista
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(producto => producto.Id == id);

        return producto is null ? NotFound() : View(producto);
    }

    // DELETE: Proceso POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto is null)
        {
            return NotFound();
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> ProductoExists(int id) =>
        _context.Productos.AnyAsync(producto => producto.Id == id);

    private static DateTime FechaVencimientoUtc(DateTime fecha) =>
        DateTime.SpecifyKind(fecha.Date, DateTimeKind.Utc);

    // RUTA PERSONALIZADA: Ignora el patrón convencional para crear una URL amigable
    [Route("promociones-del-mes/barrio-norte")]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";
        // Aquí filtraríamos con LINQ los productos con descuento
        return View();
    }
}