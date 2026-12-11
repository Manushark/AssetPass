namespace AssetPass.Application.Features.EquipmentCategories.Queries.GetEquipmentCategoryById;

public sealed class EquipmentCategoryDetailDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsDefault { get; init; }
    public bool IsActive { get; init; }
    public int EquipmentCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
