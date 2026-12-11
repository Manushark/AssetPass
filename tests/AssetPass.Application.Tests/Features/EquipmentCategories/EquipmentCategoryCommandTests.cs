using AssetPass.Application.Features.EquipmentCategories.Commands.CreateEquipmentCategory;
using AssetPass.Application.Features.EquipmentCategories.Commands.UpdateEquipmentCategory;
using Xunit;

namespace AssetPass.Application.Tests.Features.EquipmentCategories;

public class EquipmentCategoryCommandTests
{
    [Fact]
    public async Task CreateCategoryValidator_EmptyName_FailsValidation()
    {
        var validator = new CreateEquipmentCategoryCommandValidator();
        var command = new CreateEquipmentCategoryCommand
        {
            Name = ""
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task CreateCategoryValidator_NegativeDisplayOrder_FailsValidation()
    {
        var validator = new CreateEquipmentCategoryCommandValidator();
        var command = new CreateEquipmentCategoryCommand
        {
            Name = "Climatización",
            DisplayOrder = -1
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "DisplayOrder");
    }

    [Fact]
    public async Task CreateCategoryValidator_ValidData_PassesValidation()
    {
        var validator = new CreateEquipmentCategoryCommandValidator();
        var command = new CreateEquipmentCategoryCommand
        {
            Name = "Climatización",
            Description = "Equipos de aire acondicionado y HVAC",
            Icon = "ac_unit",
            DisplayOrder = 1,
            IsDefault = true
        };

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UpdateCategoryValidator_EmptyId_FailsValidation()
    {
        var validator = new UpdateEquipmentCategoryCommandValidator();
        var command = new UpdateEquipmentCategoryCommand
        {
            Id = Guid.Empty,
            Name = "Refrigeración"
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }

    [Fact]
    public async Task UpdateCategoryValidator_EmptyName_FailsValidation()
    {
        var validator = new UpdateEquipmentCategoryCommandValidator();
        var command = new UpdateEquipmentCategoryCommand
        {
            Id = Guid.NewGuid(),
            Name = "   "
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task UpdateCategoryValidator_ValidData_PassesValidation()
    {
        var validator = new UpdateEquipmentCategoryCommandValidator();
        var command = new UpdateEquipmentCategoryCommand
        {
            Id = Guid.NewGuid(),
            Name = "Refrigeración Industrial",
            Description = "Cuartos fríos y chillers",
            Icon = "kitchen",
            DisplayOrder = 2,
            IsDefault = false,
            IsActive = true
        };

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }
}
