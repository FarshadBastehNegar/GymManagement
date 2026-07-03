using System.Globalization;

namespace GymManagementRazor.Helpers;

public static class PersianDateHelper
{
    private static readonly PersianCalendar Calendar = new();

    public static string ToPersianDate(DateTime date)
    {
        var year = Calendar.GetYear(date);
        var month = Calendar.GetMonth(date);
        var day = Calendar.GetDayOfMonth(date);
        return $"{year:0000}/{month:00}/{day:00}";
    }

    public static string ToCurrency(decimal amount)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0:N0} تومان", amount);
    }
}
