namespace AssetPass.Application.Features.PublicPortal.Queries.GetPublicEquipmentPassport;

public sealed class PublicEquipmentPassportDto
{
    public string PublicId { get; init; } = string.Empty;
    public bool IsRevoked { get; init; }
    public string? RevokedMessage { get; init; }

    // Equipment public details (no internal IDs or sensitive client data)
    public string? Name { get; init; }
    public string? Brand { get; init; }
    public string? Model { get; init; }
    public string? SerialNumber { get; init; }
    public string? CategoryName { get; init; }
    public string? Status { get; init; }
    public DateTime? InstallationDate { get; init; }
    public bool HasPhoto { get; init; }

    // Optional tenant/company branding (gated by Tenant public portal flags)
    public string? CompanyName { get; init; }
    public string? CompanyPhone { get; init; }
    public string? CompanyEmail { get; init; }

    // Visibility flags exposed to UI
    public bool ShowWarranty { get; init; }
    public bool ShowMaintenanceHistory { get; init; }
    public bool ShowLastMaintenance { get; init; }
    public bool ShowNextMaintenance { get; init; }
}
