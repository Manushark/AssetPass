using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.UploadEquipmentPhoto;

public sealed class UploadEquipmentPhotoCommand
{
    public Guid EquipmentId { get; init; }
    public Stream FileStream { get; init; } = Stream.Null;
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
}

public sealed class UploadEquipmentPhotoCommandHandler
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp" };

    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _fileStorage;

    public UploadEquipmentPhotoCommandHandler(
        IApplicationDbContext db,
        IFileStorageService fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    public async Task<Result<string>> HandleAsync(
        UploadEquipmentPhotoCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        if (command.FileSizeBytes <= 0)
            return Result<string>.Failure("El archivo de imagen está vacío.");

        if (command.FileSizeBytes > MaxFileSizeBytes)
            return Result<string>.Failure("La imagen no puede superar los 5 MB.");

        var ext = Path.GetExtension(command.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext) || !AllowedContentTypes.Contains(command.ContentType.ToLowerInvariant()))
            return Result<string>.Failure("Formato de imagen no válido. Solo se permiten archivos JPG, PNG o WebP.");

        var equipment = await _db.Equipment
            .FirstOrDefaultAsync(e => e.Id == command.EquipmentId && e.TenantId == tenantId, ct);

        if (equipment is null)
            return Result<string>.NotFound("Equipo no encontrado.");

        var previousPhotoPath = equipment.PhotoPath;
        var folder = $"equipment/{tenantId}";
        var storedPath = await _fileStorage.StoreFileAsync(
            command.FileStream,
            command.FileName,
            command.ContentType,
            folder,
            ct);

        equipment.PhotoPath = storedPath;
        equipment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(previousPhotoPath))
            await _fileStorage.DeleteFileAsync(previousPhotoPath, ct);

        return Result<string>.Success(storedPath);
    }
}
