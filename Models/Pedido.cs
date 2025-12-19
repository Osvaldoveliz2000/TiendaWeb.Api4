namespace TiendaWeb.Api.Models;

public class Pedido
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public DateTime Fecha { get; set; }
    public string? Estado { get; set; }

    public decimal Total { get; set; }

    public ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();
}
