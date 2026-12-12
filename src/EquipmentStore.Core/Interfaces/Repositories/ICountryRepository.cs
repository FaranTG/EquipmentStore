using EquipmentStore.Core.Entities;
using EquipmentStore.Shared.DTOs.Country;

namespace EquipmentStore.Core.Interfaces.Repositories;

public interface ICountryRepository
{
    Task<CountryInfo[]> GetAllAsync(CancellationToken ct = default);
    Task<bool> ExistsByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    void Add(Country country);
}