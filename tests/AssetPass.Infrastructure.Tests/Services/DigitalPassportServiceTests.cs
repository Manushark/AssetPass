using AssetPass.Application.Interfaces;
using AssetPass.Infrastructure.Services;
using Xunit;

namespace AssetPass.Infrastructure.Tests.Services;

public class DigitalPassportServiceTests
{
    [Fact]
    public void QrCodeService_GenerateQrCode_ReturnsValidPngBytes()
    {
        var pdfService = new PassportPdfService();
        var qrService = new QrCodeService(pdfService);

        var png = qrService.GenerateQrCode("http://localhost:5000/p/abc123XYZ", 10);

        Assert.NotNull(png);
        Assert.True(png.Length > 100);
        // PNG magic bytes: 89 50 4E 47
        Assert.Equal(0x89, png[0]);
        Assert.Equal(0x50, png[1]);
        Assert.Equal(0x4E, png[2]);
        Assert.Equal(0x47, png[3]);
    }

    [Fact]
    public void PassportPdfService_GenerateLabelPdf_ReturnsValidPdfBytes()
    {
        var pdfService = new PassportPdfService();
        var qrService = new QrCodeService(pdfService);
        var qr = qrService.GenerateQrCode("http://localhost:5000/p/abc123XYZ", 10);

        var pdf = pdfService.GenerateLabelPdf(new PassportLabelData
        {
            CompanyName = "ClimaTech SRL",
            EquipmentName = "Chiller Carrier 30XA",
            CategoryName = "Climatización",
            Brand = "Carrier",
            Model = "30XA-120",
            SerialNumber = "SN-001",
            PublicId = "abc123XYZ",
            QrCodePng = qr
        });

        Assert.NotNull(pdf);
        Assert.True(pdf.Length > 500);
        // PDF magic bytes: %PDF-
        var header = System.Text.Encoding.ASCII.GetString(pdf, 0, 5);
        Assert.Equal("%PDF-", header);
    }
}
