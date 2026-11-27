namespace AssetPass.Application.Features.EquipmentCategories.Commands.UpdateEquipmentCategory;

public sealed class UpdateEquipmentCategoryRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsDefault { get; init; }
    public bool IsActive { get; init; } = true;
}

public sealed class UpdateEquipmentCategoryCommand
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsDefault { get; init; }
    public bool IsActive { get; init; } = true;
}
