using AssetPass.Application.Common;
using AssetPass.Application.Features.EquipmentCategories.Commands.CreateEquipmentCategory;
using AssetPass.Application.Features.EquipmentCategories.Commands.DeleteEquipmentCategory;
using AssetPass.Application.Features.EquipmentCategories.Commands.UpdateEquipmentCategory;
using AssetPass.Application.Features.EquipmentCategories.Queries.GetEquipmentCategories;
using AssetPass.Application.Features.EquipmentCategories.Queries.GetEquipmentCategoryById;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

/// <summary>
/// Manages configurable equipment categories within the authenticated tenant.
/// Multi-tenancy isolation is strictly enforced via ITenantContext.
/// </summary>
[ApiController]
[Route("api/equipment-categories")]
[Authorize]
public sealed class EquipmentCategoriesController : ControllerBase
{
    private readonly GetEquipmentCategoriesQueryHandler _getCategoriesHandler;
    private readonly GetEquipmentCategoryByIdQueryHandler _getCategoryByIdHandler;
    private readonly CreateEquipmentCategoryCommandHandler _createCategoryHandler;
    private readonly UpdateEquipmentCategoryCommandHandler _updateCategoryHandler;
    private readonly DeleteEquipmentCategoryCommandHandler _deleteCategoryHandler;
    private readonly ITenantContext _tenantContext;

    public EquipmentCategoriesController(
        GetEquipmentCategoriesQueryHandler getCategoriesHandler,
        GetEquipmentCategoryByIdQueryHandler getCategoryByIdHandler,
        CreateEquipmentCategoryCommandHandler createCategoryHandler,
        UpdateEquipmentCategoryCommandHandler updateCategoryHandler,
        DeleteEquipmentCategoryCommandHandler deleteCategoryHandler,
        ITenantContext tenantContext)
    {
        _getCategoriesHandler = getCategoriesHandler;
        _getCategoryByIdHandler = getCategoryByIdHandler;
        _createCategoryHandler = createCategoryHandler;
        _updateCategoryHandler = updateCategoryHandler;
        _deleteCategoryHandler = deleteCategoryHandler;
        _tenantContext = tenantContext;
    }

    /// <summary>
    /// Returns a paginated list of equipment categories ordered by DisplayOrder and Name.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<EquipmentCategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories([FromQuery] GetEquipmentCategoriesQuery query, CancellationToken ct)
    {
        var result = await _getCategoriesHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    /// <summary>
    /// Returns detailed equipment category information including linked equipment count.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<EquipmentCategoryDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategoryById(Guid id, CancellationToken ct)
    {
        var result = await _getCategoryByIdHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok(result.Data!));
    }

    /// <summary>
    /// Creates a new equipment category in the tenant.
    /// Accessible by Owner, Administrator.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateEquipmentCategoryCommand command, CancellationToken ct)
    {
        var result = await _createCategoryHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse.Fail(result.Error!, result.ValidationErrors));

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Data));
    }

    /// <summary>
    /// Updates an existing equipment category.
    /// Accessible by Owner, Administrator.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCategory(
        Guid id,
        [FromBody] UpdateEquipmentCategoryRequest request,
        CancellationToken ct)
    {
        var command = new UpdateEquipmentCategoryCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            Icon = request.Icon,
            DisplayOrder = request.DisplayOrder,
            IsDefault = request.IsDefault,
            IsActive = request.IsActive
        };

        var result = await _updateCategoryHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error == "Categoría de equipo no encontrada.")
                return NotFound(ApiResponse.Fail(result.Error));

            return BadRequest(ApiResponse.Fail(result.Error!, result.ValidationErrors));
        }

        return Ok(ApiResponse.Ok("Categoría de equipo actualizada exitosamente."));
    }

    /// <summary>
    /// Soft deletes an equipment category (marks IsActive as false).
    /// Accessible by Owner, Administrator.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct)
    {
        var result = await _deleteCategoryHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok("Categoría de equipo eliminada exitosamente."));
    }
}
