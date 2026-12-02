namespace AssetPass.Application.Features.Equipment.Queries.GetEquipmentById;

public sealed class EquipmentDetailDto
{
    public Guid Id { get; init; }
    public string PublicId { get; init; } = string.Empty;
    public bool IsPublicLinkActive { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Brand { get; init; }
    public string? Model { get; init; }
    public string? SerialNumber { get; init; }
    public string? Description { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime? InstallationDate { get; init; }
    public DateTime? AcquisitionDate { get; init; }
    public string? PhotoPath { get; init; }
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public Guid? EstablishmentId { get; init; }
    public string? EstablishmentName { get; init; }
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
