using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Api.Data;
using TiendaWeb.Api.Models;

namespace TiendaWeb.Api.Controllers;

[ApiController]
[Route("api/carrito")]
[Authorize]
public class CarritoController : ControllerBase
{
    private readonly PostgresContext _context;

    public CarritoController(PostgresContext context)
    {
        _context = context;
    }

    [HttpPost("agregar")]
    public async Task<IActionResult> Agregar([FromQuery] int clienteId, [FromQuery] int productoId, [FromQuery] int cantidad)
    {
        if (cantidad <= 0) return BadRequest("Cantidad inválida");

        var item = new Carrito
        {
            ClienteId = clienteId,
            ProductoId = productoId,
            Cantidad = cantidad
        };

        _context.Carritos.Add(item);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("{clienteId:int}")]
    public async Task<IActionResult> Ver(int clienteId)
    {
        var carrito = await _context.Carritos
            .Where(c => c.ClienteId == clienteId)
            .Include(c => c.Producto)
            .ToListAsync();

        return Ok(carrito);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Quitar(int id)
    {
        var item = await _context.Carritos.FindAsync(id);
        if (item == null) return NotFound();

        _context.Carritos.Remove(item);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
