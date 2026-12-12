using EquipmentStore.Shared.DTOs.Country;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Services;

public interface ICountryService
{
    Task<ApiResponse<CountryInfo[]>> GetAllAsync(CancellationToken ct = default);
    Task<ApiResponse<CountryInfo>> CreateAsync(CountrySave request, CancellationToken ct = default);
}