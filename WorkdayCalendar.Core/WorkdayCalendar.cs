namespace WorkdayCalendar.Core;

public class WorkdayCalendar
{
    private TimeOnly _workdayStart = new(0, 0);
    private TimeOnly _workdayEnd = new(0, 0);
    private readonly HashSet<DateOnly> _holidays = [];
    private readonly HashSet<(int Month, int Day)> _recurringHolidays = [];

    /// <summary>
    /// Sets the start and stop time of the workday
    /// </summary>
    public void SetWorkdayStartAndStop(DateTime start, DateTime stop)
    {
        _workdayStart = TimeOnly.FromDateTime(start);
        _workdayEnd = TimeOnly.FromDateTime(stop);
    }

    /// <summary>
    /// Mark a specific date as a holiday
    /// </summary>
    public void SetHoliday(DateTime date)
    {
        _holidays.Add(DateOnly.FromDateTime(date));
    }

    /// <summary>
    /// Mark a recurring holiday; Only the month and day are taken into account
    /// </summary>
    public void SetRecurringHoliday(DateTime date)
    {
        _recurringHolidays.Add((date.Month, date.Day));
    }

    /// <summary>
    /// Calculate a new date/time by adding the specified increment in workdays.
    /// </summary>
    public DateTime GetWorkdayIncrement(DateTime startDate, double incrementInWorkdays)
    {
        // Normalize start time if startDate is outside working hours
        var currentDate = NormalizeToWorkingHours(startDate);
        var hoursInWorkday = (_workdayEnd - _workdayStart).TotalHours;

        // Handle negative increments
        var goingBackwards = incrementInWorkdays < 0;
        var directionMultiplier = goingBackwards ? -1 : 1;

        var remainingDays = Math.Abs(incrementInWorkdays);

        while (remainingDays > 0)
        {
            var currentTime = TimeOnly.FromDateTime(currentDate);

            if (IsWorkday(currentDate))
            {
                // How much of the current day can be used:
                double availableHours;
                if (goingBackwards)
                {
                    availableHours = (currentTime - _workdayStart).TotalHours / hoursInWorkday;
                }
                else
                {
                    availableHours = (_workdayEnd - currentTime).TotalHours / hoursInWorkday;
                }

                if (remainingDays <= availableHours)
                {
                    // We are done!
                    var hoursToAdd = remainingDays * hoursInWorkday * directionMultiplier;
                    currentDate = currentDate.AddHours(hoursToAdd);
                    break;
                }


                // Use the remaining portion of the current day
                remainingDays -= availableHours;
                currentDate = goingBackwards
                    ? GetPreviousWorkdayEnd(currentDate)
                    : GetNextWorkdayStart(currentDate);
            }
            else
            {
                // Go to next or previous workday
                currentDate = goingBackwards
                    ? GetPreviousWorkdayEnd(currentDate)
                    : GetNextWorkdayStart(currentDate);
            }
        }

        return currentDate;
    }

    private DateTime NormalizeToWorkingHours(DateTime dateTime)
    {
        var time = TimeOnly.FromDateTime(dateTime);
        var date = DateOnly.FromDateTime(dateTime);

        // If the provided time is before work hours, normalize to the start of work hours on the same day
        if (time < _workdayStart)
        {
            return date.ToDateTime(_workdayStart);
        }

        // If the provided time is after work hours, normalize to the start of work hours on the next day
        if (time > _workdayEnd)
        {
            return GetNextWorkdayStart(dateTime);
        }

        return dateTime;
    }

    private bool IsWorkday(DateTime date)
    {
        var dayOfWeek = date.DayOfWeek;
        if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
        {
            return false;
        }

        var dateOnly = DateOnly.FromDateTime(date);
        if (_holidays.Contains(dateOnly))
        {
            return false;
        }

        if (_recurringHolidays.Contains((date.Month, date.Day)))
        {
            return false;
        }

        return true;
    }

    private DateTime GetNextWorkdayStart(DateTime current)
    {
        var next = DateOnly.FromDateTime(current).AddDays(1);

        while (!IsWorkday(next.ToDateTime(TimeOnly.MinValue)))
        {
            next = next.AddDays(1);
        }

        return next.ToDateTime(_workdayStart);
    }

    private DateTime GetPreviousWorkdayEnd(DateTime current)
    {
        var previous = DateOnly.FromDateTime(current).AddDays(-1);

        while (!IsWorkday(previous.ToDateTime(TimeOnly.MinValue)))
        {
            previous = previous.AddDays(-1);
        }

        return previous.ToDateTime(_workdayEnd);
    }
}