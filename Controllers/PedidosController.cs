using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Api.Data;
using TiendaWeb.Api.Models;

namespace TiendaWeb.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly PostgresContext _context;

    public PedidosController(PostgresContext context)
    {
        _context = context;
    }

    [HttpPost("confirmar")]
    public async Task<IActionResult> Confirmar([FromQuery] int clienteId)
    {
        var carrito = await _context.Carritos
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync();

        if (!carrito.Any()) return BadRequest("Carrito vacío");

        var pedido = new Pedido
        {
            ClienteId = clienteId,
            Fecha = DateTime.Now,
            Estado = "Pendiente",
            Total = 0
        };

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        foreach (var item in carrito)
        {
            var producto = await _context.Productos.FindAsync(item.ProductoId);
            if (producto == null) continue;

            _context.DetallePedidos.Add(new DetallePedido
            {
                PedidoId = pedido.Id,
                ProductoId = producto.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio
            });

            pedido.Total += producto.Precio * item.Cantidad;
        }

        _context.Carritos.RemoveRange(carrito);
        await _context.SaveChangesAsync();

        return Ok(pedido);
    }
}
