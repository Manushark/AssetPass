using AssetPass.Application.Features.Equipment.Commands.CreateEquipment;
using AssetPass.Application.Features.Equipment.Commands.UpdateEquipment;
using AssetPass.Domain.Enums;
using Xunit;

namespace AssetPass.Application.Tests.Features.Equipment;

public class EquipmentCommandTests
{
    [Fact]
    public async Task CreateEquipmentValidator_EmptyName_FailsValidation()
    {
        var validator = new CreateEquipmentCommandValidator();
        var command = new CreateEquipmentCommand
        {
            ClientId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            Name = ""
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task CreateEquipmentValidator_EmptyClientId_FailsValidation()
    {
        var validator = new CreateEquipmentCommandValidator();
        var command = new CreateEquipmentCommand
        {
            ClientId = Guid.Empty,
            CategoryId = Guid.NewGuid(),
            Name = "Chiller Carrier 30XA"
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "ClientId");
    }

    [Fact]
    public async Task CreateEquipmentValidator_ValidData_PassesValidation()
    {
        var validator = new CreateEquipmentCommandValidator();
        var command = new CreateEquipmentCommand
        {
            ClientId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            Name = "Chiller Carrier 30XA",
            Brand = "Carrier",
            Model = "30XA-120",
            SerialNumber = "SN-998877",
            Status = EquipmentStatus.Active
        };

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UpdateEquipmentValidator_EmptyId_FailsValidation()
    {
        var validator = new UpdateEquipmentCommandValidator();
        var command = new UpdateEquipmentCommand
        {
            Id = Guid.Empty,
            ClientId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            Name = "Chiller Carrier 30XA"
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }
}
