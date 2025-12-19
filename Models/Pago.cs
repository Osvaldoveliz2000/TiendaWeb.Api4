namespace TiendaWeb.Api.Models;

public class Pago
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    public string? MetodoPago { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public bool Pagado { get; set; }
}
