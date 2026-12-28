namespace WilCvBuilder.Web.Services;

public static class SkillParser
{
    public static List<string> Parse(string? skills)
    {
        return (skills ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(skill => !string.IsNullOrWhiteSpace(skill))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(30)
            .ToList();
    }
}
