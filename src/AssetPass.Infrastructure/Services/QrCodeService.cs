using AssetPass.Application.Interfaces;
using QRCoder;

namespace AssetPass.Infrastructure.Services;

public sealed class QrCodeService : IQrCodeService
{
    private readonly IPassportPdfService _pdfService;

    public QrCodeService(IPassportPdfService pdfService)
    {
        _pdfService = pdfService;
    }

    public byte[] GenerateQrCode(string content, int pixelsPerModule = 10)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.M);
        var qrCode = new PngByteQRCode(data);
        return qrCode.GetGraphic(pixelsPerModule);
    }

    public byte[] GenerateQrPdf(string qrContent, string equipmentName, string? companyName, string? companyLogoPath)
    {
        var qrPng = GenerateQrCode(qrContent, 10);
        return _pdfService.GenerateLabelPdf(new PassportLabelData
        {
            CompanyName = companyName ?? "AssetPass",
            EquipmentName = equipmentName,
            CategoryName = "Digital Passport",
            PublicId = qrContent.Split('/').LastOrDefault() ?? qrContent,
            QrCodePng = qrPng
        });
    }
}
