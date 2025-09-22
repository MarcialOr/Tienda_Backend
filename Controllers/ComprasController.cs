using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Data;
using API.Models;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComprasController : ControllerBase
    {
        private readonly TiendaDbContext _context;

        public ComprasController(TiendaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Compra>>> GetCompras()
        {
            return await _context.Compras.Include(c => c.Producto).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Compra>> GetCompra(int id)
        {
            var compra = await _context.Compras.Include(c => c.Producto).FirstOrDefaultAsync(c => c.Id == id);
            if (compra == null)
                return NotFound();

            return compra;
        }
        
        [HttpPost]
        public async Task<ActionResult<Compra>> PostCompra([FromBody] Compra compra)
        {
            if (compra == null || compra.ProductoId <= 0 || compra.Cantidad <= 0)
                return BadRequest("Datos inválidos.");

            // Evita que EF intente insertar el objeto Producto
            compra.Producto = null;

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCompra), new { id = compra.Id }, compra);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra == null)
                return NotFound();

            _context.Compras.Remove(compra);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("mas-vendidos")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductosMasVendidos()
        {
            var resultados = await _context.Compras
                .Include(c => c.Producto)
                .GroupBy(c => new { c.ProductoId, c.Producto.Nombre })
                .Select(g => new
                {
                    ProductoId = g.Key.ProductoId,
                    Nombre = g.Key.Nombre,
                    TotalVendidos = g.Sum(c => c.Cantidad)
                })
                .OrderByDescending(r => r.TotalVendidos)
                .ToListAsync();

            return Ok(resultados);
        }
    }
}
