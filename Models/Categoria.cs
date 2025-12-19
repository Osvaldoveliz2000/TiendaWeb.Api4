using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TiendaWeb.Api.Models;

[Table("categorias")] // nombre exacto de la tabla en minúsculas
public class Categoria
{
    [Column("categoriaid")]
    public int CategoriaId { get; set; } // Clave primaria

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    // Relación con los productos
    [JsonIgnore] // Evita ciclos al serializar Categoria -> Producto -> Categoria
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
