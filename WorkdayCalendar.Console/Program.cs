Console.WriteLine("=== WorkdayCalendar Test App ===\n");

var calendar = new WorkdayCalendar.Core.WorkdayCalendar();

// Initialize the start and end time of the work day
calendar.SetWorkdayStartAndStop(
    new DateTime(2004, 1, 1, 8, 0, 0),
    new DateTime(2004, 1, 1, 16, 0, 0));

// Setting the holidays (I am using the holidays from the example)
// May 17 (recurring)
calendar.SetRecurringHoliday(new DateTime(2004, 5, 17)); 
// May 27, 2004 (specific)
calendar.SetHoliday(new DateTime(2004, 5, 27)); 

Console.WriteLine("WorkdayCalendar Configuration:");
Console.WriteLine("- Working hours: 08:00 - 16:00");
Console.WriteLine("- Recurring holiday: May 17");
Console.WriteLine("- Specific holiday: May 27, 2004");
Console.WriteLine();

// Test cases from the assignment
var testCases = new[]
{
    (Start: new DateTime(2004, 5, 24, 18, 5, 0), Increment: -5.5f),
    (Start: new DateTime(2004, 5, 24, 19, 3, 0), Increment: 44.723656f),
    (Start: new DateTime(2004, 5, 24, 18, 3, 0), Increment: -6.7470217f),
    (Start: new DateTime(2004, 5, 24, 8, 3, 0), Increment: 12.782709f),
    (Start: new DateTime(2004, 5, 24, 7, 3, 0), Increment: 8.276628f)
};

Console.WriteLine("Test Results:");
Console.WriteLine(new string('-', 80));

foreach (var (start, increment) in testCases)
{
    var result = calendar.GetWorkdayIncrement(start, increment);
    Console.WriteLine(
        $"{start:dd.MM.yyyy HH:mm} with the addition of {increment} working days is {result:dd.MM.yyyy HH:mm}");
}

Console.WriteLine(new string('-', 80));
Console.WriteLine("");

// Interactive mode
while (true)
{
    Console.WriteLine("Enter your own test (or press Enter to exit):");
    Console.Write("Start date (dd.MM.yyyy HH:mm): ");
    
    var dateInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(dateInput))
    {
        break;
    }

    if (!DateTime.TryParseExact(dateInput, "dd.MM.yyyy HH:mm", 
            System.Globalization.CultureInfo.InvariantCulture, 
            System.Globalization.DateTimeStyles.None, 
            out var startDate))
    {
        Console.WriteLine("Invalid date format. Please use dd.MM.yyyy HH:mm (e.g., 24.05.2004 18:05)\n");
        continue;
    }

    Console.Write("Workday increment (e.g., 5.5 or -3.2): ");
    var incrementInput = Console.ReadLine();
    
    if (!double.TryParse(incrementInput, out var increment))
    {
        Console.WriteLine("Invalid increment. Please enter a number.\n");
        continue;
    }

    try
    {
        var result = calendar.GetWorkdayIncrement(startDate, increment);
        Console.WriteLine($"\nResult: {result:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"{startDate:dd.MM.yyyy HH:mm} with the addition of {increment} working days is {result:dd.MM.yyyy HH:mm}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}\n");
    }
}

Console.WriteLine("\nThank you for using the WorkdayCalendar app!");