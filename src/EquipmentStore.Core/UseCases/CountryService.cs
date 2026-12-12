using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.Country;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.UseCases;

public class CountryService : ICountryService
{
    private const string DuplicateNameMessage = "Страна с таким названием уже существует";

    private readonly ICountryRepository _countryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CountryService(ICountryRepository countryRepository, IUnitOfWork unitOfWork)
    {
        _countryRepository = countryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<CountryInfo[]>> GetAllAsync(CancellationToken ct = default)
    {
        CountryInfo[] countries = await _countryRepository.GetAllAsync(ct);
        return ApiResponse<CountryInfo[]>.Success(countries);
    }

    public async Task<ApiResponse<CountryInfo>> CreateAsync(CountrySave request, CancellationToken ct = default)
    {
        if (await _countryRepository.ExistsByNameAsync(request.Name.Trim(), ct))
        {
            return ApiResponse<CountryInfo>.Fail(DuplicateNameMessage);
        }

        Country country = CreateEntity(request);

        _countryRepository.Add(country);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse<CountryInfo>.Success(MapToInfo(country));
    }

    private static Country CreateEntity(CountrySave request) => new()
    {
        Name = request.Name.Trim()
    };

    private static CountryInfo MapToInfo(Country country) => new
    (
        country.Id,
        country.Name
    );
}