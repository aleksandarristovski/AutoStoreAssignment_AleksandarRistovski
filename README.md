# WorkdayCalendar

A .NET 9 library for calculating business days with support for holidays and custom working hours.

## Description

This project implements a workday calendar that calculates date/time increments measured in working days, excluding weekends and holidays.
It was created as a solution to a software engineering assignment requested by AutoStore. The solution is modernized with .NET 9 features.

## Features

- ✅ Calculate workday increments (positive and negative)
- ✅ Support for recurring holidays (e.g., May 17 every year)
- ✅ Support for specific one-time holidays
- ✅ Configurable working hours (e.g., 8:00 AM - 4:00 PM)
- ✅ Automatic weekend exclusion (Saturday/Sunday)
- ✅ Handles time normalization for inputs outside working hours
- ✅ Comprehensive unit tests with xUnit
- ✅ Interactive console demo application

## Project Structure

WorkdayCalendar/
├── WorkdayCalendar.Core/ # Class library
│ └── WorkdayCalendar.cs # Main implementation
├── WorkdayCalendar.Console/ # Demo application
│ └── Program.cs # Interactive testing
└── WorkdayCalendar.Tests/ # Unit tests

## Requirements

- .NET 9 SDK

## Getting Started

### Installation

1. Clone this repository
2. Compile the project.
   `dotnet build`

### Running the Console Demo

`dotnet run --project WorkdayCalendar.Console`

The console application includes:
- Pre-configured test cases from the original specification
- Interactive mode where you can input your own dates and increments

### Running Tests

`dotnet test`

### Test Cases from Specification

The implementation correctly handles the following test cases:

| Start Date & Time     | Increment   | Expected Result      |
|-----------------------|-------------|----------------------|
| 24-05-2004 18:05      | -5.5        | 14-05-2004 12:00     |
| 24-05-2004 19:03      | 44.723656   | 27-07-2004 13:47     |
| 24-05-2004 18:03      | -6.7470217  | 13-05-2004 10:02     |
| 24-05-2004 08:03      | 12.782709   | 10-06-2004 14:18     |
| 24-05-2004 07:03      | 8.276628    | 04-06-2004 10:12     |

## API Reference

### `SetWorkdayStartAndStop(DateTime start, DateTime stop)`

Sets the start and stop time of the workday. Only the time component is used.

### `SetHoliday(DateTime date)`

Marks a specific date as a holiday. Only the date component is used.

### `SetRecurringHoliday(DateTime date)`

Marks a recurring holiday that occurs every year on the same month and day.

### `GetWorkdayIncrement(DateTime startDate, double incrementInWorkdays)`

Calculates a new date/time by adding the specified increment in workdays. Returns a `DateTime` that always falls within working hours.

## Implementation Details

- Uses modern .NET 9 types: `DateOnly` and `TimeOnly`
- Normalizes input times to working hours automatically
- Efficiently handles both positive and negative increments
- Supports fractional workdays (e.g., 5.5 days)
- All dates/times returned are guaranteed to be within working hours

## Technologies Used

- .NET 9
- C# 13
- xUnit (testing framework)
- JetBrains Rider (IDE)

## Author

Aleksandar Ristovski

## License

MIT License - feel free to use this code for learning and projects.

## Acknowledgments

Based on a classic software engineering assignment originally written in 2004 for Java, modernized for .NET 9.