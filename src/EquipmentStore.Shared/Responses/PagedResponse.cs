namespace EquipmentStore.Shared.Responses;

public record PagedResponse<TData>
(
    TData[] Items,
    int TotalCount
);