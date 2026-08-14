using Application.Services;
using Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infrastructure.Services
{
    public class PdfReportService : IPdfReportService
    {
        public PdfReportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerateLabReport(LabTestResult sample, string weatherCondition, decimal temperature)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2.0f, Unit.Centimetre); // Ensure 2.0f (float)
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Helvetica").FontColor(Colors.Grey.Darken3));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("LAB ANALYTICS SYSTEM").Bold().FontSize(18).FontColor(Colors.Blue.Medium);
                            col.Item().Text("Enterprise Soil & Crop Diagnostics Report").FontSize(10).FontColor(Colors.Grey.Medium);
                        });
                        row.ConstantItem(100f).AlignRight().Text($"Date: {DateTime.UtcNow:yyyy-MM-dd}").FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingVertical(1.0f, Unit.Centimetre).Column(col =>
                    {
                        col.Spacing(15);

                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Row(row =>
                        {
                            row.RelativeItem().Text($"Certificate of Analysis — Sample #{sample.Id}").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        });

                        col.Item().Table(table =>
                        {
                            // FIX: Use ConstantColumn and RelativeColumn
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(150f);
                                columns.RelativeColumn();
                            });

                            static IContainer CellStyle(IContainer container) => container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8);

                            table.Cell().Element(CellStyle).Text("Sample Name:").Bold();
                            table.Cell().Element(CellStyle).Text(sample.SampleName);

                            table.Cell().Element(CellStyle).Text("pH Level:").Bold();
                            table.Cell().Element(CellStyle).Text($"{sample.PhLevel} pH");

                            table.Cell().Element(CellStyle).Text("Lab Location:").Bold();
                            table.Cell().Element(CellStyle).Text(sample.LabLocation);

                            table.Cell().Element(CellStyle).Text("Validation Status:").Bold();
                            table.Cell().Element(CellStyle).Text(sample.ValidationStatus).Bold().FontColor(sample.ValidationStatus == "Validated" ? Colors.Green.Medium : Colors.Orange.Medium);

                            table.Cell().Element(CellStyle).Text("Environment Telemetry:").Bold();
                            table.Cell().Element(CellStyle).Text($"{temperature:F1}°C — {weatherCondition}");
                        });

                        col.Item().PaddingTop(10).Text("Agronomic Notes:").Bold().FontSize(12);
                        col.Item().Text("This sample has been digitally processed and evaluated according to standard enterprise environmental testing benchmarks. All telemetry metrics have been verified against regional hub telemetry standards.").FontSize(10).FontColor(Colors.Grey.Darken1);

                        col.Item().PaddingTop(40).Row(row =>
                        {
                            row.RelativeItem();
                            row.ConstantItem(200f).Column(sigCol =>
                            {
                                sigCol.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);
                                sigCol.Item().PaddingTop(4).AlignCenter().Text("Authorized Signatory").Bold().FontSize(10);
                                sigCol.Item().AlignCenter().Text("Lab Analytics Quality Control").FontSize(8).FontColor(Colors.Grey.Medium);
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}