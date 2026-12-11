using AssetPass.Domain.Enums;

namespace AssetPass.Application.Features.Equipment.Queries.GetEquipment;

public sealed class EquipmentDto
{
    public Guid Id { get; init; }
    public string PublicId { get; init; } = string.Empty;
    public bool IsPublicLinkActive { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Brand { get; init; }
    public string? Model { get; init; }
    public string? SerialNumber { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? PhotoPath { get; init; }
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public Guid? EstablishmentId { get; init; }
    public string? EstablishmentName { get; init; }
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public sealed class GetEquipmentQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public Guid? ClientId { get; init; }
    public Guid? EstablishmentId { get; init; }
    public Guid? CategoryId { get; init; }
    public EquipmentStatus? Status { get; init; }
}
