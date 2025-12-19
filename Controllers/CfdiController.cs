using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Xml.Linq;
using TiendaWeb.Api.Data;

namespace TiendaWeb.Api.Controllers;

[ApiController]
[Route("api/cfdi")]
[Authorize]
public class CfdiController : ControllerBase
{
    private readonly PostgresContext _context;

    public CfdiController(PostgresContext context)
    {
        _context = context;
    }

    [HttpGet("{pedidoId:int}")]
    public async Task<IActionResult> GenerarXml(int pedidoId)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.DetallePedidos)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido == null) return NotFound();
        if (pedido.Cliente == null) return BadRequest("Pedido sin cliente fiscal asociado");

        decimal subtotal = pedido.DetallePedidos.Sum(d => d.PrecioUnitario * d.Cantidad);
        decimal iva = Math.Round(subtotal * 0.16m, 2);
        decimal total = subtotal + iva;

        XNamespace cfdi = "http://www.sat.gob.mx/cfd/4";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var comprobante = new XElement(cfdi + "Comprobante",
            new XAttribute("Version", "4.0"),
            new XAttribute("Serie", "A"),
            new XAttribute("Folio", pedido.Id),
            new XAttribute("Fecha", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
            new XAttribute("FormaPago", "01"),
            new XAttribute("Moneda", "MXN"),
            new XAttribute("SubTotal", subtotal),
            new XAttribute("Total", total),
            new XAttribute("TipoDeComprobante", "I"),
            new XAttribute("Exportacion", "01"),
            new XAttribute(XNamespace.Xmlns + "cfdi", cfdi),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi)
        );

        // ===== EMISOR (fijo) =====
        comprobante.Add(
            new XElement(cfdi + "Emisor",
                new XAttribute("Rfc", "AAA010101AAA"),
                new XAttribute("Nombre", "TIENDA DEMO SA DE CV"),
                new XAttribute("RegimenFiscal", "601")
            )
        );

        // ===== RECEPTOR =====
        comprobante.Add(
            new XElement(cfdi + "Receptor",
                new XAttribute("Rfc", pedido.Cliente.RFC),
                new XAttribute("Nombre", pedido.Cliente.RazonSocial),
                new XAttribute("UsoCFDI", pedido.Cliente.UsoCFDI),
                new XAttribute("DomicilioFiscalReceptor", "64000"),
                new XAttribute("RegimenFiscalReceptor", pedido.Cliente.RegimenFiscal)
            )
        );

        // ===== CONCEPTOS =====
        var conceptos = new XElement(cfdi + "Conceptos");

        foreach (var d in pedido.DetallePedidos)
        {
            decimal importe = d.PrecioUnitario * d.Cantidad;
            decimal ivaItem = Math.Round(importe * 0.16m, 2);

            conceptos.Add(
                new XElement(cfdi + "Concepto",
                    new XAttribute("ClaveProdServ", "01010101"),
                    new XAttribute("Cantidad", d.Cantidad),
                    new XAttribute("ClaveUnidad", "H87"),
                    new XAttribute("Descripcion", d.Producto?.Nombre ?? "(sin nombre)"),
                    new XAttribute("ValorUnitario", d.PrecioUnitario),
                    new XAttribute("Importe", importe),
                    new XElement(cfdi + "Impuestos",
                        new XElement(cfdi + "Traslados",
                            new XElement(cfdi + "Traslado",
                                new XAttribute("Base", importe),
                                new XAttribute("Impuesto", "002"),
                                new XAttribute("TipoFactor", "Tasa"),
                                new XAttribute("TasaOCuota", "0.160000"),
                                new XAttribute("Importe", ivaItem)
                            )
                        )
                    )
                )
            );
        }

        comprobante.Add(conceptos);

        // ===== IMPUESTOS =====
        comprobante.Add(
            new XElement(cfdi + "Impuestos",
                new XAttribute("TotalImpuestosTrasladados", iva),
                new XElement(cfdi + "Traslados",
                    new XElement(cfdi + "Traslado",
                        new XAttribute("Impuesto", "002"),
                        new XAttribute("TipoFactor", "Tasa"),
                        new XAttribute("TasaOCuota", "0.160000"),
                        new XAttribute("Importe", iva)
                    )
                )
            )
        );

        var xml = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            comprobante
        );

        return File(
            Encoding.UTF8.GetBytes(xml.ToString(SaveOptions.DisableFormatting)),
            "application/xml",
            $"CFDI_{pedidoId}.xml"
        );
    }
}
