using WilCvBuilder.Web.Services;

namespace WilCvBuilder.Tests;

public class CvDateFormatterTests
{
    [Fact]
    public void Range_NoEndDate_ReturnsPresent()
    {
        // Arrange
        var start = new DateTime(2026, 10, 1);

        // Act
        var result = CvDateFormatter.Range(start, null);

        // Assert
        Assert.Equal("Oct 2026 - Present", result);
    }

    [Fact]
    public void Range_ClosedRange_ReturnsStartAndEnd()
    {
        // Arrange
        var start = new DateTime(2026, 10, 1);
        var end = new DateTime(2026, 12, 1);

        // Act
        var result = CvDateFormatter.Range(start, end);

        // Assert
        Assert.Equal("Oct 2026 - Dec 2026", result);
    }

    [Fact]
    public void Range_SameMonthDifferentDays_ReturnsDayRange()
    {
        // Arrange
        var start = new DateTime(2026, 10, 2);
        var end = new DateTime(2026, 10, 5);

        // Act
        var result = CvDateFormatter.Range(start, end);

        // Assert
        Assert.Equal("2-5 Oct 2026", result);
    }

    [Fact]
    public void Range_SameDate_ReturnsSingleDay()
    {
        // Arrange
        var start = new DateTime(2026, 10, 2);
        var end = new DateTime(2026, 10, 2);

        // Act
        var result = CvDateFormatter.Range(start, end);

        // Assert
        Assert.Equal("2 Oct 2026", result);
    }
}