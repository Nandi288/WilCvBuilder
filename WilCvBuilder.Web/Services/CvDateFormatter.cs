using System.Globalization;

namespace WilCvBuilder.Web.Services;

public static class CvDateFormatter
{
    public static string Range(DateTime start, DateTime? end)
    {
        var startDate = start.ToString("MMM yyyy", CultureInfo.InvariantCulture);
        var endDate = end?.ToString("MMM yyyy", CultureInfo.InvariantCulture) ?? "Present";

        return $"{startDate} - {endDate}";
    }
}
