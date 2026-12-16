using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Retorno360Tacna.SERVICES
{
    public class PedimentosFacturasPdfService
    {
        public void GenerarDetallePorCliente(
            string rutaArchivo,
            string periodo,
            string titulo,
            string columnaFactura,
            int pedimentosImportacion,
            int pedimentosExportacion,
            IReadOnlyList<PedimentoFacturaDetalle> detalle,
            string generadoPor)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            int totalFacturas = detalle.Sum(x => x.CantidadFacturas);

            Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(24);
                    page.DefaultTextStyle(t => t.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Reporte de Pedimentos y Facturas").FontSize(18).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text(titulo).FontSize(11).Bold();
                        col.Item().Text($"Periodo: {periodo}").FontColor(Colors.Grey.Darken1);
                        col.Item().Text($"Columna de factura: {columnaFactura}").FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingVertical(8).Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Row(r =>
                        {
                            r.RelativeItem().Element(Card).Column(c =>
                            {
                                c.Item().Text("Pedimentos importación").FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(pedimentosImportacion.ToString("N0")).FontSize(16).Bold();
                            });

                            r.RelativeItem().Element(Card).Column(c =>
                            {
                                c.Item().Text("Pedimentos exportación").FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(pedimentosExportacion.ToString("N0")).FontSize(16).Bold();
                            });

                            r.RelativeItem().Element(Card).Column(c =>
                            {
                                c.Item().Text("Facturas totales").FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(totalFacturas.ToString("N0")).FontSize(16).Bold();
                            });
                        });

                        col.Item().Text("Detalle por pedimento").FontSize(12).Bold();

                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(4);
                                c.RelativeColumn(3);
                                c.RelativeColumn(2);
                            });

                            t.Header(h =>
                            {
                                h.Cell().Element(HeaderCell).Text("Pedimento");
                                h.Cell().Element(HeaderCell).Text("Tipo");
                                h.Cell().Element(HeaderCell).AlignRight().Text("Facturas");
                            });

                            foreach (var row in detalle)
                            {
                                t.Cell().Element(BodyCell).Text(row.Pedimento);
                                t.Cell().Element(BodyCell).Text(row.TipoOperacion);
                                t.Cell().Element(BodyCell).AlignRight().Text(row.CantidadFacturas.ToString("N0"));
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span($"Generado por: {generadoPor} | ");
                        x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                        x.Span(" | Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf(rutaArchivo);
        }

        public void GenerarResumenGlobal(
            string rutaArchivo,
            string periodo,
            IReadOnlyList<ResumenRazonClientePedimentosFacturas> filas,
            string generadoPor)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            int totalImp = filas.Sum(x => x.PedimentosImportacion);
            int totalExp = filas.Sum(x => x.PedimentosExportacion);
            int totalFact = filas.Sum(x => x.Facturas);

            Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(24);
                    page.DefaultTextStyle(t => t.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Reporte Global de Pedimentos y Facturas").FontSize(18).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text($"Periodo: {periodo}").FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingVertical(8).Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Row(r =>
                        {
                            r.RelativeItem().Element(Card).Column(c =>
                            {
                                c.Item().Text("Total pedimentos imp.").FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(totalImp.ToString("N0")).FontSize(16).Bold();
                            });
                            r.RelativeItem().Element(Card).Column(c =>
                            {
                                c.Item().Text("Total pedimentos exp.").FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(totalExp.ToString("N0")).FontSize(16).Bold();
                            });
                            r.RelativeItem().Element(Card).Column(c =>
                            {
                                c.Item().Text("Total facturas").FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(totalFact.ToString("N0")).FontSize(16).Bold();
                            });
                        });

                        col.Item().Text("Resumen por razón social y cliente").FontSize(12).Bold();

                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(4);
                                c.RelativeColumn(4);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                            });

                            t.Header(h =>
                            {
                                h.Cell().Element(HeaderCell).Text("Razón social");
                                h.Cell().Element(HeaderCell).Text("Cliente");
                                h.Cell().Element(HeaderCell).AlignRight().Text("Imp.");
                                h.Cell().Element(HeaderCell).AlignRight().Text("Exp.");
                                h.Cell().Element(HeaderCell).AlignRight().Text("Facturas");
                            });

                            foreach (var row in filas)
                            {
                                t.Cell().Element(BodyCell).Text(row.RazonSocial);
                                t.Cell().Element(BodyCell).Text(row.Cliente);
                                t.Cell().Element(BodyCell).AlignRight().Text(row.PedimentosImportacion.ToString("N0"));
                                t.Cell().Element(BodyCell).AlignRight().Text(row.PedimentosExportacion.ToString("N0"));
                                t.Cell().Element(BodyCell).AlignRight().Text(row.Facturas.ToString("N0"));
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span($"Generado por: {generadoPor} | ");
                        x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                        x.Span(" | Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf(rutaArchivo);
        }

        private static IContainer Card(IContainer c) =>
            c.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Background(Colors.Grey.Lighten5);

        private static IContainer HeaderCell(IContainer c) =>
            c.Background(Colors.Blue.Darken2).PaddingVertical(6).PaddingHorizontal(8)
             .DefaultTextStyle(x => x.FontColor(Colors.White).Bold());

        private static IContainer BodyCell(IContainer c) =>
            c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(4).PaddingHorizontal(8);
    }
}
