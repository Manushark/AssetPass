using AssetPass.Domain.Enums;

namespace AssetPass.Application.Features.ServiceOrders.Commands.CreateServiceOrder;

public sealed class CreateServiceOrderCommand
{
    public Guid EquipmentId { get; init; }
    public Guid? AssignedTechnicianId { get; init; }
    public ServiceType ServiceType { get; init; } = ServiceType.Maintenance;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime? ScheduledDate { get; init; }
    public int Priority { get; init; }
    public string? IdempotencyKey { get; init; }
}
