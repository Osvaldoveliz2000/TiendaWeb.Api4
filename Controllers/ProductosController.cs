using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Api.Data;
using TiendaWeb.Api.Models;

namespace TiendaWeb.Api.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly PostgresContext _context;

    public ProductosController(PostgresContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .ToListAsync();

        return Ok(productos);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _context.Productos.FindAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Producto p)
    {
        _context.Productos.Add(p);
        await _context.SaveChangesAsync();
        return Ok(p);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Producto p)
    {
        if (id != p.ProductoId) return BadRequest();

        _context.Entry(p).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return Ok(p);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _context.Productos.FindAsync(id);
        if (p == null) return NotFound();

        _context.Productos.Remove(p);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
