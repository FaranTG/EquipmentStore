using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.UseCases;

public class CatalogItemService<T> : ICatalogItemService<T> where T : CatalogItem
{
    private const string NotFoundMessage = "Запись не найдена";
    private const string DuplicateNameMessage = "Запись с таким наименованием уже существует";
    private const string InUseMessage = "Нельзя удалить запись, так как она используется в позициях техники";

    private readonly ICatalogItemRepository<T> _catalogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Func<string, string?, T> _entityFactory;

    public CatalogItemService(
        ICatalogItemRepository<T> catalogRepository,
        IUnitOfWork unitOfWork,
        Func<string, string?, T> entityFactory)
    {
        _catalogRepository = catalogRepository;
        _unitOfWork = unitOfWork;
        _entityFactory = entityFactory;
    }

    public async Task<ApiResponse<PagedResponse<CatalogItemInfo>>> GetPagedAsync(
        PaginationFilter filter,
        CancellationToken ct = default)
    {
        PagedResponse<CatalogItemInfo> result = await _catalogRepository.GetPagedAsync(filter, ct);
        return ApiResponse<PagedResponse<CatalogItemInfo>>.Success(result);
    }

    public async Task<ApiResponse<CatalogItemLookup[]>> GetLookupAsync(CancellationToken ct = default)
    {
        CatalogItemLookup[] items = await _catalogRepository.GetLookupAsync(ct);
        return ApiResponse<CatalogItemLookup[]>.Success(items);
    }

    public async Task<ApiResponse<CatalogItemInfo>> CreateAsync(
        CatalogItemSave request,
        CancellationToken ct = default)
    {
        if (await _catalogRepository.ExistsByNameAsync(request.Name.Trim(), ct: ct))
        {
            return ApiResponse<CatalogItemInfo>.Fail(DuplicateNameMessage);
        }

        T entity = _entityFactory(request.Name.Trim(), NormalizeDescription(request.Description));

        _catalogRepository.Add(entity);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse<CatalogItemInfo>.Success(MapToInfo(entity));
    }

    public async Task<ApiResponse<CatalogItemInfo>> UpdateAsync(
        int id,
        CatalogItemSave request,
        CancellationToken ct = default)
    {
        T? entity = await _catalogRepository.GetByIdAsync(id, ct);
        if (entity is null)
        {
            return ApiResponse<CatalogItemInfo>.Fail(NotFoundMessage);
        }

        if (await _catalogRepository.ExistsByNameAsync(request.Name.Trim(), excludeId: id, ct: ct))
        {
            return ApiResponse<CatalogItemInfo>.Fail(DuplicateNameMessage);
        }

        UpdateEntity(entity, request);

        _catalogRepository.Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse<CatalogItemInfo>.Success(MapToInfo(entity));
    }

    public async Task<ApiResponse> DeleteAsync(int id, CancellationToken ct = default)
    {
        T? entity = await _catalogRepository.GetByIdAsync(id, ct);
        if (entity is null)
        {
            return ApiResponse.Success();
        }

        if (await _catalogRepository.IsInUseAsync(id, ct))
        {
            return ApiResponse.Fail(InUseMessage);
        }

        _catalogRepository.Delete(entity);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse.Success();
    }

    private static void UpdateEntity(T entity, CatalogItemSave request)
    {
        entity.Name = request.Name.Trim();
        entity.Description = NormalizeDescription(request.Description);
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private static CatalogItemInfo MapToInfo(T entity) => new
    (
        entity.Id,
        entity.Name,
        entity.Description ?? string.Empty,
        entity.CreatedAt,
        entity.CreatedBy?.Name ?? string.Empty,
        entity.UpdatedAt,
        entity.UpdatedBy?.Name
    );
}