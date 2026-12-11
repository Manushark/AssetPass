using AssetPass.Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AssetPass.Infrastructure.Services;

public sealed class PassportPdfService : IPassportPdfService
{
    static PassportPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateLabelPdf(PassportLabelData data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(105, 74, Unit.Millimetre);
                page.Margin(6, Unit.Millimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken4));

                page.Content().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(6).Row(row =>
                {
                    row.RelativeItem(3).Column(col =>
                    {
                        col.Spacing(2);
                        col.Item().Text(data.CompanyName).Bold().FontSize(10).FontColor(Colors.Blue.Darken2);
                        col.Item().Text(data.EquipmentName).Bold().FontSize(11);
                        col.Item().Text(data.CategoryName).FontSize(8).FontColor(Colors.Grey.Darken1);

                        if (!string.IsNullOrWhiteSpace(data.Brand) || !string.IsNullOrWhiteSpace(data.Model))
                        {
                            col.Item().Text($"{data.Brand} {data.Model}".Trim()).FontSize(8);
                        }

                        if (!string.IsNullOrWhiteSpace(data.SerialNumber))
                        {
                            col.Item().Text($"S/N: {data.SerialNumber}").FontSize(8);
                        }

                        col.Item().PaddingTop(4).Text($"ID: {data.PublicId}").FontSize(7).FontColor(Colors.Grey.Medium);
                    });

                    row.ConstantItem(6);

                    row.RelativeItem(2).AlignMiddle().AlignCenter().Column(col =>
                    {
                        if (data.QrCodePng.Length > 0)
                        {
                            col.Item().Width(26, Unit.Millimetre).Image(data.QrCodePng);
                        }
                        col.Item().AlignCenter().Text("Escanear Pasaporte").FontSize(6.5f).FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        });

        return document.GeneratePdf();
    }
}
