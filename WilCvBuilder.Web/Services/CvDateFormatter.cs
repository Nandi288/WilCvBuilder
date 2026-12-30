using System.Globalization;

namespace WilCvBuilder.Web.Services;

public static class CvDateFormatter
{
    public static string Range(DateTime start, DateTime? end)
    {
        if (end.HasValue && start.Year == end.Value.Year && start.Month == end.Value.Month)
        {
            if (start.Day == end.Value.Day)
            {
                return start.ToString("d MMM yyyy", CultureInfo.InvariantCulture);
            }

            return $"{start.Day}-{end.Value.ToString("d MMM yyyy", CultureInfo.InvariantCulture)}";
        }

        var startDate = start.ToString("MMM yyyy", CultureInfo.InvariantCulture);
        var endDate = end?.ToString("MMM yyyy", CultureInfo.InvariantCulture) ?? "Present";

        return $"{startDate} - {endDate}";
    }
}