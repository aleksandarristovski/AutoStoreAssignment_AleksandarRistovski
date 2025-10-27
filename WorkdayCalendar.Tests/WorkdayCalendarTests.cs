using WorkdayCalendar.Core;

namespace WorkdayCalendar.Tests;

public class WorkdayCalendarTests
{
    private Core.WorkdayCalendar CreateStandardCalendar()
    {
        var calendar = new Core.WorkdayCalendar();
        
        calendar.SetWorkdayStartAndStop(
            new DateTime(2025, 1, 1, 8, 0, 0),
            new DateTime(2025, 1, 1, 16, 0, 0));
        
        // Labor Day
        calendar.SetRecurringHoliday(new DateTime(2025, 5, 1));
        // Day of Liberation
        calendar.SetRecurringHoliday(new DateTime(2025, 5, 8));
        // Constitution Day
        calendar.SetRecurringHoliday(new DateTime(2025, 5, 17));
        // Ascension Day 
        calendar.SetHoliday(new DateTime(2025, 5, 29));
        
        return calendar;
    }

    [Fact]
    public void GetWorkdayIncrement_WithTimeBeforeWorkday_NormalizesToWorkdayStart()
    {
        // Arrange
        var calendar = CreateStandardCalendar();
        var start = new DateTime(2025, 5, 24, 7, 3, 0);

        // Act
        var result = calendar.GetWorkdayIncrement(start, 0);

        // Assert
        Assert.Equal(8, result.Hour);
        Assert.Equal(0, result.Minute);
    }

    [Fact]
    public void GetWorkdayIncrement_SkipsWeekends()
    {
        // Arrange
        var calendar = CreateStandardCalendar();
        var friday = new DateTime(2025, 5, 16, 15, 0, 0); // Friday

        // Act
        var result = calendar.GetWorkdayIncrement(friday, 1.5);

        // Assert
        Assert.Equal(DayOfWeek.Tuesday, result.DayOfWeek);
    }

    [Fact]
    public void GetWorkdayIncrement_SkipsHolidays()
    {
        // Arrange
        var calendar = CreateStandardCalendar();
        var beforeHoliday = new DateTime(2025, 5, 28, 8, 0, 0);

        // Act
        var result = calendar.GetWorkdayIncrement(beforeHoliday, 2);

        // Assert - Should skip May 28 (holiday)
        Assert.Equal(30, result.Day);
    }

    [Fact]
    public void SetWorkdayStartAndStop_UpdatesWorkingHours()
    {
        // Arrange
        var calendar = new Core.WorkdayCalendar();
        calendar.SetWorkdayStartAndStop(
            new DateTime(2025, 1, 1, 9, 0, 0),
            new DateTime(2025, 1, 1, 17, 0, 0));

        // Act
        var result = calendar.GetWorkdayIncrement(
            new DateTime(2025, 5, 24, 8, 0, 0), 0);

        // Assert - Should normalize to 9:00
        Assert.Equal(9, result.Hour);
    }
    
    [Theory]
    [InlineData("2025-04-30 18:05:00", 2, "2025-05-05 16:00:00")]
    [InlineData("2025-04-30 18:05:00", 7.5, "2025-05-14 12:00:00")]
    [InlineData("2025-05-04 18:05:00", 20.25, "2025-06-04 10:00:00")]
    [InlineData("2025-05-21 14:00:00", 0.125, "2025-05-21 15:00:00")]
    public void GetWorkdayIncrement_WithLargePositiveIncrement_ReturnsCorrectDate(
        string startStr, 
        double increment, 
        string expectedStr)
    {
        // Arrange
        var calendar = CreateStandardCalendar();
        var start = DateTime.Parse(startStr);
        var expected = DateTime.Parse(expectedStr);

        // Act
        var result = calendar.GetWorkdayIncrement(start, increment);

        // Assert
        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData("2025-05-24 18:05:00", -5.5, "2025-05-16 12:00:00")]
    [InlineData("2025-05-25 19:03:00", -12, "2025-05-07 08:00:00")]
    [InlineData("2025-05-26 02:03:00", -16, "2025-04-30 08:00:00")]
    [InlineData("2025-05-26 02:03:00", -43.45, "2025-03-21 12:24:00")]
    [InlineData("2025-05-21 14:00:00", -0.125, "2025-05-21 13:00:00")]
    public void GetWorkdayIncrement_WithNegativeIncrement_ReturnsCorrectDate(
        string startStr, 
        double increment, 
        string expectedStr)
    {
        // Arrange
        var calendar = CreateStandardCalendar();
        var start = DateTime.Parse(startStr);
        var expected = DateTime.Parse(expectedStr);
        
        // Act
        var result = calendar.GetWorkdayIncrement(start, increment);

        // Assert
        Assert.Equal(expected, result);
    }
}