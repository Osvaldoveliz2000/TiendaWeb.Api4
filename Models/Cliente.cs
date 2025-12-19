namespace TiendaWeb.Api.Models;

public class Cliente
{
    public int Id { get; set; }

    public string RFC { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;

    public string RegimenFiscal { get; set; } = string.Empty;
    public string UsoCFDI { get; set; } = string.Empty;
}
