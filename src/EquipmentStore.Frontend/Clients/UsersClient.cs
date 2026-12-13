using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.DTOs.User;
using EquipmentStore.Shared.Enums;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Clients;

public class UsersClient(HttpClient httpClient)
{
    private const string BaseUrl = "api/users";

    public Task<ApiResponse<PagedResponse<UserInfo>>> GetPagedAsync(PaginationFilter filter) =>
        httpClient.GetAsync($"{BaseUrl}{filter.ToQueryString()}")
            .ExtractApiResponse<PagedResponse<UserInfo>>();

    public Task<ApiResponse> SetApprovalAsync(int id, bool isApproved) =>
        httpClient.PatchAsync($"{BaseUrl}/{id}/approval?isApproved={isApproved}", null)
            .ExtractApiResponse();

    public Task<ApiResponse> ChangeRoleAsync(int id, UserRole newRole) =>
        httpClient.PatchAsync($"{BaseUrl}/{id}/role?newRole={newRole}", null)
            .ExtractApiResponse();
}