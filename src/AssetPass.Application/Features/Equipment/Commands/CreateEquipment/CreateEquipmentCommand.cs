using AssetPass.Domain.Enums;

namespace AssetPass.Application.Features.Equipment.Commands.CreateEquipment;

public sealed class CreateEquipmentCommand
{
    public Guid ClientId { get; init; }
    public Guid? EstablishmentId { get; init; }
    public Guid CategoryId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Brand { get; init; }
    public string? Model { get; init; }
    public string? SerialNumber { get; init; }
    public string? Description { get; init; }
    public EquipmentStatus Status { get; init; } = EquipmentStatus.Active;
    public DateTime? InstallationDate { get; init; }
    public DateTime? AcquisitionDate { get; init; }
}
