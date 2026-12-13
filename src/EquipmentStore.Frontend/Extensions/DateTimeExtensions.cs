namespace EquipmentStore.Frontend.Extensions;

public static class DateTimeExtensions
{
    public static string ToLocalDisplay(this DateTime utcDateTime) =>
        utcDateTime.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

    public static string ToLocalDisplay(this DateTime? utcDateTime) =>
        utcDateTime.HasValue ? utcDateTime.Value.ToLocalDisplay() : "—";
}