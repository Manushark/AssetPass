using System.Security.Cryptography;
using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.CreateEquipment;

public sealed class CreateEquipmentCommandHandler
{
    private const string PublicIdAlphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz_-";
    private const int PublicIdLength = 21;

    private readonly IApplicationDbContext _db;
    private readonly IValidator<CreateEquipmentCommand> _validator;
    private readonly ISubscriptionLimitService? _limitService;

    public CreateEquipmentCommandHandler(
        IApplicationDbContext db,
        IValidator<CreateEquipmentCommand> validator,
        ISubscriptionLimitService? limitService = null)
    {
        _db = db;
        _validator = validator;
        _limitService = limitService;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateEquipmentCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var valResult = await _validator.ValidateAsync(command, ct);
        if (!valResult.IsValid)
            return Result<Guid>.Failure(valResult.Errors.Select(e => e.ErrorMessage).ToArray());

        if (_limitService is not null)
        {
            var limitCheck = await _limitService.EnsureCanCreateEquipmentAsync(tenantId, ct);
            if (!limitCheck.IsSuccess)
                return Result<Guid>.Failure(limitCheck.Error!);
        }

        var clientExists = await _db.Clients
            .AnyAsync(c => c.Id == command.ClientId && c.TenantId == tenantId, ct);
        if (!clientExists)
            return Result<Guid>.NotFound("Cliente no encontrado en la empresa.");

        var categoryExists = await _db.EquipmentCategories
            .AnyAsync(c => c.Id == command.CategoryId && c.TenantId == tenantId && c.IsActive, ct);
        if (!categoryExists)
            return Result<Guid>.NotFound("Categoría de equipo no encontrada o inactiva.");

        if (command.EstablishmentId.HasValue)
        {
            var establishmentValid = await _db.Establishments
                .AnyAsync(e => e.Id == command.EstablishmentId.Value
                    && e.ClientId == command.ClientId
                    && e.TenantId == tenantId, ct);
            if (!establishmentValid)
                return Result<Guid>.NotFound("El establecimiento especificado no pertenece al cliente o no existe.");
        }

        var publicId = await GenerateUniquePublicIdAsync(ct);

        var equipment = new Domain.Entities.Equipment
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ClientId = command.ClientId,
            EstablishmentId = command.EstablishmentId,
            CategoryId = command.CategoryId,
            Name = command.Name.Trim(),
            PublicId = publicId,
            IsPublicLinkActive = true,
            Brand = command.Brand?.Trim(),
            Model = command.Model?.Trim(),
            SerialNumber = command.SerialNumber?.Trim(),
            Description = command.Description?.Trim(),
            Status = command.Status,
            InstallationDate = command.InstallationDate,
            AcquisitionDate = command.AcquisitionDate,
            CreatedAt = DateTime.UtcNow
        };

        _db.Equipment.Add(equipment);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(equipment.Id);
    }

    private async Task<string> GenerateUniquePublicIdAsync(CancellationToken ct)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var candidate = new string(RandomNumberGenerator.GetItems<char>(PublicIdAlphabet, PublicIdLength));
            var exists = await _db.Equipment.IgnoreQueryFilters().AnyAsync(e => e.PublicId == candidate, ct);
            if (!exists)
                return candidate;
        }

        return Guid.NewGuid().ToString("N")[..21];
    }
}
