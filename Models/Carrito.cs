namespace TiendaWeb.Api.Models;

public class Carrito
{
    public int Id { get; set; }
    public int ClienteId { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public int Cantidad { get; set; }
}
