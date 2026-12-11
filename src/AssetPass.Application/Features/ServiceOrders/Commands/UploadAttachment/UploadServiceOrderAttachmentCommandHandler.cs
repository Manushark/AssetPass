using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.ServiceOrders.Commands.UploadAttachment;

public sealed class UploadServiceOrderAttachmentCommand
{
    public Guid ServiceOrderId { get; init; }
    public Stream FileStream { get; init; } = Stream.Null;
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
}

public sealed class UploadServiceOrderAttachmentCommandHandler
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };

    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _fileStorage;

    public UploadServiceOrderAttachmentCommandHandler(
        IApplicationDbContext db,
        IFileStorageService fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    public async Task<Result<Guid>> HandleAsync(
        UploadServiceOrderAttachmentCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        if (command.FileSizeBytes <= 0)
            return Result<Guid>.Failure("El archivo adjunto está vacío.");

        if (command.FileSizeBytes > MaxFileSizeBytes)
            return Result<Guid>.Failure("El archivo adjunto no puede superar los 10 MB.");

        var ext = Path.GetExtension(command.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return Result<Guid>.Failure("Formato no permitido. Use JPG, PNG, WebP o PDF.");

        var orderExists = await _db.ServiceOrders
            .AnyAsync(o => o.Id == command.ServiceOrderId && o.TenantId == tenantId, ct);
        if (!orderExists)
            return Result<Guid>.NotFound("Orden de servicio no encontrada.");

        var folder = $"service-orders/{tenantId}/{command.ServiceOrderId}";
        var storedPath = await _fileStorage.StoreFileAsync(
            command.FileStream,
            command.FileName,
            command.ContentType,
            folder,
            ct);

        var attachment = new ServiceOrderAttachment
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ServiceOrderId = command.ServiceOrderId,
            FileName = Path.GetFileName(command.FileName),
            StoragePath = storedPath,
            ContentType = command.ContentType,
            FileSizeBytes = command.FileSizeBytes,
            CreatedAt = DateTime.UtcNow
        };

        _db.ServiceOrderAttachments.Add(attachment);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(attachment.Id);
    }
}
