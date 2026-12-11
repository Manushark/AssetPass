namespace AssetPass.Application.Interfaces;

public sealed class PassportLabelData
{
    public string CompanyName { get; init; } = string.Empty;
    public string EquipmentName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public string? Brand { get; init; }
    public string? Model { get; init; }
    public string? SerialNumber { get; init; }
    public string PublicId { get; init; } = string.Empty;
    public byte[] QrCodePng { get; init; } = Array.Empty<byte>();
}

/// <summary>
/// Generates printable PDF labels for digital equipment passports.
/// </summary>
public interface IPassportPdfService
{
    byte[] GenerateLabelPdf(PassportLabelData data);
}
