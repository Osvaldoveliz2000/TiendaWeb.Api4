using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Api.Data;
using TiendaWeb.Api.Models;

namespace TiendaWeb.Api.Controllers;

[ApiController]
[Route("api/facturas")]
[Authorize]
public class FacturasController : ControllerBase
{
    private readonly PostgresContext _context;
    private readonly IWebHostEnvironment _env;

    public FacturasController(PostgresContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet("{pedidoId:int}")]
    public async Task<IActionResult> Generar(int pedidoId)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.DetallePedidos)
            .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido == null) return NotFound();

        var emisor = new EmpresaFiscal();

        decimal subtotal = pedido.DetallePedidos.Sum(d => d.PrecioUnitario * d.Cantidad);
        decimal iva = Math.Round(subtotal * 0.16m, 2);
        decimal total = subtotal + iva;

        using var ms = new MemoryStream();
        using var writer = new PdfWriter(ms);
        using var pdf = new PdfDocument(writer);
        var doc = new Document(pdf);

        var fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var fontItalic = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE);

        // ===== LOGO (opcional) =====
        var logoPath = Path.Combine(_env.WebRootPath ?? string.Empty, "logo.png");
        if (!string.IsNullOrWhiteSpace(_env.WebRootPath) && System.IO.File.Exists(logoPath))
        {
            var logo = new Image(ImageDataFactory.Create(logoPath)).SetWidth(120);
            doc.Add(logo);
        }

        // ===== TITULO =====
        doc.Add(new Paragraph("FACTURA FISCAL (CFDI)")
            .SetFont(fontBold)
            .SetFontSize(18)
            .SetTextAlignment(TextAlignment.CENTER));

        doc.Add(new Paragraph($"Pedido #: {pedido.Id}"));
        doc.Add(new Paragraph($"Fecha: {pedido.Fecha:dd/MM/yyyy}"));
        doc.Add(new Paragraph(" "));

        // ===== EMISOR =====
        doc.Add(new Paragraph("EMISOR").SetFont(fontBold));
        doc.Add(new Paragraph($"RFC: {emisor.RFC}"));
        doc.Add(new Paragraph($"Razón Social: {emisor.RazonSocial}"));
        doc.Add(new Paragraph($"Régimen Fiscal: {emisor.RegimenFiscal}"));
        doc.Add(new Paragraph($"CP: {emisor.CP}"));

        doc.Add(new Paragraph(" "));

        // ===== RECEPTOR =====
        doc.Add(new Paragraph("RECEPTOR").SetFont(fontBold));

        var receptor = pedido.Cliente;
        doc.Add(new Paragraph($"RFC: {receptor?.RFC ?? pedido.ClienteId.ToString()}"));
        doc.Add(new Paragraph($"Razón Social: {receptor?.RazonSocial ?? "(no registrado)"}"));
        doc.Add(new Paragraph($"Régimen Fiscal: {receptor?.RegimenFiscal ?? "(no registrado)"}"));
        doc.Add(new Paragraph($"Uso CFDI: {receptor?.UsoCFDI ?? "(no registrado)"}"));

        doc.Add(new Paragraph(" "));

        // ===== TABLA FISCAL =====
        var table = new Table(6).UseAllAvailableWidth();

        table.AddHeaderCell(Header("Clave Prod", fontBold));
        table.AddHeaderCell(Header("Descripción", fontBold));
        table.AddHeaderCell(Header("Precio", fontBold));
        table.AddHeaderCell(Header("Cantidad", fontBold));
        table.AddHeaderCell(Header("IVA", fontBold));
        table.AddHeaderCell(Header("Importe", fontBold));

        foreach (var d in pedido.DetallePedidos)
        {
            decimal importe = d.PrecioUnitario * d.Cantidad;
            decimal ivaItem = Math.Round(importe * 0.16m, 2);

            table.AddCell("01010101");
            table.AddCell(d.Producto?.Nombre ?? "(sin nombre)");
            table.AddCell($"${d.PrecioUnitario}");
            table.AddCell(d.Cantidad.ToString());
            table.AddCell($"${ivaItem}");
            table.AddCell($"${importe}");
        }

        doc.Add(table);

        // ===== TOTALES =====
        doc.Add(new Paragraph(" "));
        doc.Add(new Paragraph($"SUBTOTAL: ${subtotal}").SetTextAlignment(TextAlignment.RIGHT));
        doc.Add(new Paragraph($"IVA 16%: ${iva}").SetTextAlignment(TextAlignment.RIGHT));
        doc.Add(new Paragraph($"TOTAL: ${total}")
            .SetFont(fontBold)
            .SetFontSize(14)
            .SetTextAlignment(TextAlignment.RIGHT));

        // ===== LEYENDA LEGAL =====
        doc.Add(new Paragraph(" "));
        doc.Add(new Paragraph("Este documento es una representación impresa de un CFDI (NO TIMBRADO).")
            .SetFont(fontItalic)
            .SetFontSize(9));

        doc.Close();

        return File(ms.ToArray(), "application/pdf", $"Factura_{pedidoId}.pdf");
    }

    private static Cell Header(string text, PdfFont fontBold)
    {
        return new Cell()
            .Add(new Paragraph(text).SetFont(fontBold))
            .SetBackgroundColor(ColorConstants.LIGHT_GRAY)
            .SetTextAlignment(TextAlignment.CENTER);
    }
}
