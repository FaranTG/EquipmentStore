using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Equipment;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.UseCases;

public class EquipmentService : IEquipmentService
{
    private const string EquipmentNotFoundMessage = "Позиция техники не найдена";
    private const string TypeNotFoundMessage = "Выбранный тип техники не найден";
    private const string ManufacturerNotFoundMessage = "Выбранный производитель не найден";
    private const string CountryNotFoundMessage = "Выбранная страна поставки не найдена";

    private readonly IEquipmentRepository _equipmentRepository;
    private readonly ICatalogItemRepository<EquipmentType> _typeRepository;
    private readonly ICatalogItemRepository<EquipmentManufacturer> _manufacturerRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IUnitOfWork _unitOfWork;

    public EquipmentService(
        IEquipmentRepository equipmentRepository,
        ICatalogItemRepository<EquipmentType> typeRepository,
        ICatalogItemRepository<EquipmentManufacturer> manufacturerRepository,
        ICountryRepository countryRepository,
        IFileStorageService fileStorageService,
        IUnitOfWork unitOfWork)
    {
        _equipmentRepository = equipmentRepository;
        _typeRepository = typeRepository;
        _manufacturerRepository = manufacturerRepository;
        _countryRepository = countryRepository;
        _fileStorageService = fileStorageService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<PagedResponse<EquipmentInfo>>> GetFilteredAsync(
        EquipmentFilter filter,
        PaginationFilter pagination,
        CancellationToken ct = default)
    {
        PagedResponse<EquipmentInfo> result = await _equipmentRepository.GetFilteredAsync(filter, pagination, ct);
        return ApiResponse<PagedResponse<EquipmentInfo>>.Success(result);
    }

    public async Task<ApiResponse<EquipmentInfoById>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        Equipment? equipment = await _equipmentRepository.GetByIdAsync(id, ct);
        if (equipment is null)
        {
            return ApiResponse<EquipmentInfoById>.Fail(EquipmentNotFoundMessage);
        }

        return ApiResponse<EquipmentInfoById>.Success(MapToInfoById(equipment));
    }

    public async Task<ApiResponse<CatalogItemLookup[]>> GetAvailableCatalogItemsAsync<T>(
        EquipmentFilter filter,
        string? catalogSearch = null,
        CancellationToken ct = default) where T : CatalogItem
    {
        CatalogItemLookup[] items = await _equipmentRepository.GetAvailableCatalogItemsAsync<T>(filter, catalogSearch, ct);
        return ApiResponse<CatalogItemLookup[]>.Success(items);
    }

    public async Task<ApiResponse<EquipmentInfo>> CreateAsync(
        EquipmentSave request,
        CancellationToken ct = default)
    {
        string? validationError = await ValidateReferencesAsync(request, ct);
        if (validationError is not null)
        {
            return ApiResponse<EquipmentInfo>.Fail(validationError);
        }

        Equipment equipment = CreateEntity(request);

        _equipmentRepository.Add(equipment);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse<EquipmentInfo>.Success(MapToInfo(equipment));
    }

    public async Task<ApiResponse<EquipmentInfo>> UpdateAsync(
        int id,
        EquipmentSave request,
        CancellationToken ct = default)
    {
        Equipment? equipment = await _equipmentRepository.GetByIdAsync(id, ct);
        if (equipment is null)
        {
            return ApiResponse<EquipmentInfo>.Fail(EquipmentNotFoundMessage);
        }

        string? validationError = await ValidateReferencesAsync(request, ct);
        if (validationError is not null)
        {
            return ApiResponse<EquipmentInfo>.Fail(validationError);
        }

        string? oldPhotoLink = equipment.PhotoLink;
        string? newPhotoLink = NormalizePhotoLink(request.PhotoLink);

        UpdateEntity(equipment, request, newPhotoLink);

        _equipmentRepository.Update(equipment);
        await _unitOfWork.SaveChangesAsync(ct);

        if (oldPhotoLink is not null && oldPhotoLink != newPhotoLink)
        {
            await _fileStorageService.DeleteFileAsync(oldPhotoLink, ct);
        }

        return ApiResponse<EquipmentInfo>.Success(MapToInfo(equipment));
    }

    public async Task<ApiResponse> DeleteAsync(int id, CancellationToken ct = default)
    {
        Equipment? equipment = await _equipmentRepository.GetByIdAsync(id, ct);
        if (equipment is null)
        {
            return ApiResponse.Success();
        }

        string? photoLink = equipment.PhotoLink;

        _equipmentRepository.Delete(equipment);
        await _unitOfWork.SaveChangesAsync(ct);

        await _fileStorageService.DeleteFileAsync(photoLink, ct);

        return ApiResponse.Success();
    }

    private async Task<string?> ValidateReferencesAsync(EquipmentSave request, CancellationToken ct)
    {
        EquipmentType? type = await _typeRepository.GetByIdAsync(request.EquipmentTypeId, ct);
        if (type is null)
        {
            return TypeNotFoundMessage;
        }

        EquipmentManufacturer? manufacturer = await _manufacturerRepository.GetByIdAsync(request.EquipmentManufacturerId, ct);
        if (manufacturer is null)
        {
            return ManufacturerNotFoundMessage;
        }

        if (!await _countryRepository.ExistsByIdAsync(request.SupplyCountryId, ct))
        {
            return CountryNotFoundMessage;
        }

        return null;
    }

    private static Equipment CreateEntity(EquipmentSave request) => new()
    {
        PhotoLink = NormalizePhotoLink(request.PhotoLink),
        EquipmentTypeId = request.EquipmentTypeId,
        EquipmentManufacturerId = request.EquipmentManufacturerId,
        Model = request.Model.Trim(),
        SupplyCountryId = request.SupplyCountryId,
        Price = request.Price
    };

    private static void UpdateEntity(Equipment equipment, EquipmentSave request, string? normalizedPhotoLink)
    {
        equipment.PhotoLink = normalizedPhotoLink;
        equipment.EquipmentTypeId = request.EquipmentTypeId;
        equipment.EquipmentManufacturerId = request.EquipmentManufacturerId;
        equipment.Model = request.Model.Trim();
        equipment.SupplyCountryId = request.SupplyCountryId;
        equipment.Price = request.Price;
    }

    private static string? NormalizePhotoLink(string? photoLink) =>
        string.IsNullOrWhiteSpace(photoLink) ? null : photoLink.Trim();

    private static EquipmentInfoById MapToInfoById(Equipment equipment) => new
    (
        equipment.Id,
        equipment.PhotoLink,
        equipment.EquipmentTypeId,
        equipment.EquipmentManufacturerId,
        equipment.Model,
        equipment.SupplyCountryId,
        equipment.Price
    );

    private static EquipmentInfo MapToInfo(Equipment equipment) => new
    (
        equipment.Id,
        equipment.PhotoLink,
        equipment.EquipmentType?.Name ?? string.Empty,
        equipment.EquipmentManufacturer?.Name ?? string.Empty,
        equipment.Model,
        equipment.SupplyCountry?.Name ?? string.Empty,
        equipment.Price,
        equipment.CreatedAt,
        equipment.CreatedBy?.Name ?? string.Empty,
        equipment.UpdatedAt,
        equipment.UpdatedBy?.Name
    );
}