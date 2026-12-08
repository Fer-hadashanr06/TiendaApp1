using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context) => _context = context;

    // GET: /Productos  (AsNoTracking: solo lectura, más rápido)
    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos.AsNoTracking().Include(p => p.Categoria).ToListAsync();
        return View(productos);
    }

    // GET: /Productos/Create
    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View();
    }

    // POST: /Productos/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        // La propiedad de navegación no viene del formulario
        ModelState.Remove(nameof(Producto.Categoria));
        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync();
            return View(producto);
        }
        _context.Add(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategoriasAsync() =>
        ViewBag.Categorias = new SelectList(
            await _context.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre");

    // ============================================================
    // RUTA SEO-FRIENDLY (Attribute Routing)
    // Ignora el patrón convencional {controller}/{action} y crea una
    // URL amigable, legible y fácil de recordar para los vecinos.
    // SEO: una URL descriptiva con palabras clave ("promociones",
    // "barrio-norte") posiciona mejor que /Productos/OfertasEspeciales.
    // Escalabilidad: la URL pública no cambia aunque se renombre la
    // acción o el controlador (desacopla URL de la implementación).
    // ============================================================
    [Route("promociones-del-mes/barrio-norte")]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";
        // Aquí filtraríamos con LINQ los productos con descuento
        return View();
    }
}
