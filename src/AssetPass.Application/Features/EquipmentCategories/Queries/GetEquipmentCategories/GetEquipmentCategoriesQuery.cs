namespace AssetPass.Application.Features.EquipmentCategories.Queries.GetEquipmentCategories;

public sealed class EquipmentCategoryDto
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
}

public sealed class GetEquipmentCategoriesQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? Search { get; init; }
    public bool? IsActive { get; init; }
}
