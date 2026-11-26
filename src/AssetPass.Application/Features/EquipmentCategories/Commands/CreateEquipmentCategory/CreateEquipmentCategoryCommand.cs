namespace AssetPass.Application.Features.EquipmentCategories.Commands.CreateEquipmentCategory;

public sealed class CreateEquipmentCategoryCommand
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsDefault { get; init; }
}
