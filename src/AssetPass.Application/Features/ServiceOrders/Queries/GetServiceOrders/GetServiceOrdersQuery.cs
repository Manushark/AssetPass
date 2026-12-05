using AssetPass.Domain.Enums;

namespace AssetPass.Application.Features.ServiceOrders.Queries.GetServiceOrders;

public sealed class ServiceOrderDto
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string ServiceType { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime? ScheduledDate { get; init; }
    public DateTime? CompletedDate { get; init; }
    public int Priority { get; init; }
    public Guid EquipmentId { get; init; }
    public string EquipmentName { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public int AttachmentsCount { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class GetServiceOrdersQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public ServiceOrderStatus? Status { get; init; }
    public ServiceType? ServiceType { get; init; }
    public Guid? EquipmentId { get; init; }
}
