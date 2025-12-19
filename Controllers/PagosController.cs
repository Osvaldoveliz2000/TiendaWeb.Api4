using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Api.Data;
using TiendaWeb.Api.Models;

namespace TiendaWeb.Api.Controllers;

[ApiController]
[Route("api/pagos")]
[Authorize]
public class PagosController : ControllerBase
{
    private readonly PostgresContext _context;

    public PagosController(PostgresContext context)
    {
        _context = context;
    }

    [HttpPost("pagar")]
    public async Task<IActionResult> Pagar([FromQuery] int pedidoId, [FromQuery] string metodo)
    {
        if (string.IsNullOrWhiteSpace(metodo))
            return BadRequest("Método inválido");

        var pedido = await _context.Pedidos.FindAsync(pedidoId);
        if (pedido == null) return NotFound("Pedido no existe");

        // Evitar doble pago (mínimo viable)
        var yaPagado = await _context.Pagos.AnyAsync(p => p.PedidoId == pedidoId && p.Pagado);
        if (yaPagado) return Conflict("Pedido ya fue pagado");

        var pago = new Pago
        {
            PedidoId = pedidoId,
            MetodoPago = metodo,
            Monto = pedido.Total,
            FechaPago = DateTime.Now,
            Pagado = true
        };

        pedido.Estado = "Pagado";

        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync();

        return Ok(pago);
    }
}
