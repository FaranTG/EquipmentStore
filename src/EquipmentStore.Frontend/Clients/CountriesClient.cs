using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Shared.DTOs.Country;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Clients;

public class CountriesClient(HttpClient httpClient)
{
    private const string BaseUrl = "api/countries";

    public Task<ApiResponse<CountryInfo[]>> GetAllAsync() =>
        httpClient.GetAsync(BaseUrl)
            .ExtractApiResponse<CountryInfo[]>();

    public Task<ApiResponse<CountryInfo>> CreateAsync(CountrySave request) =>
        httpClient.PostAsJsonAsync(BaseUrl, request)
            .ExtractApiResponse<CountryInfo>();
}