using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Shared.DTOs.Country;
using Microsoft.EntityFrameworkCore;

namespace EquipmentStore.Infrastructure.Data.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly AppDbContext _context;

    public CountryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CountryInfo[]> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Countries
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CountryInfo(c.Id, c.Name))
            .ToArrayAsync(ct);
    }

    public async Task<bool> ExistsByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Countries
            .AsNoTracking()
            .AnyAsync(c => c.Id == id, ct);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
    {
        string lowerName = name.ToLower();

        return await _context.Countries
            .AsNoTracking()
            .AnyAsync(c => c.Name.ToLower() == lowerName, ct);
    }

    public void Add(Country country)
    {
        _context.Countries.Add(country);
    }
}