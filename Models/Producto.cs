using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaWeb.Api.Models;

[Table("productos")]
public class Producto
{
    [Column("productoid")]
    public int ProductoId { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [Column("precio")]
    public decimal Precio { get; set; }

    [Column("stock")]
    public int Stock { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("categoriaid")]
    public int CategoriaId { get; set; }

    [ForeignKey("CategoriaId")]
    public virtual Categoria? Categoria { get; set; }
}
