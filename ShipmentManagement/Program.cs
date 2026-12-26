using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// The current time in Part A is fixed by the assignment.
DateTime nowUtc = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

// Task 09: values that live for the whole day
StringBuilder dayList = new StringBuilder();
int shipmentCount = 0;
int scheduledCount = 0;
int inTransitCount = 0;
int overdueCount = 0;
int onTimeCount = 0;
int lateCount = 0;
TimeSpan totalTripTime = TimeSpan.Zero;
bool processAnother = true;

while (processAnother)
{
    // Task 01
    string reference;

    while (true)
    {
        reference = Ask("Shipment reference:").ToUpperInvariant();

        bool isValid = reference.Length == 7
            && reference.StartsWith("SH-", StringComparison.Ordinal);

        for (int i = 3; isValid && i < reference.Length; i++)
        {
            if (!char.IsAsciiDigit(reference[i]))
            {
                isValid = false;
            }
        }

        if (isValid)
        {
            break;
        }

        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
    }

    // Task 02
    string customerName;

    while (true)
    {
        string input = Ask("Customer name:");

        StringBuilder name = new StringBuilder();
        bool isValid = input.Length > 0;
        bool startOfWord = true;

        for (int i = 0; isValid && i < input.Length; i++)
        {
            char c = input[i];

            if (c == ' ')
            {
                startOfWord = true;
            }
            else if (!char.IsLetter(c))
            {
                isValid = false;
            }
            else if (startOfWord)
            {
                if (name.Length > 0)
                {
                    name.Append(' ');
                }

                name.Append(char.ToUpperInvariant(c));
                startOfWord = false;
            }
            else
            {
                name.Append(char.ToLowerInvariant(c));
            }
        }

        if (isValid)
        {
            customerName = name.ToString();
            break;
        }

        Console.WriteLine("Invalid name. Use letters and spaces only.");
    }

    // Task 03
    string origin;

    while (true)
    {
        origin = ToCenterName(Ask("Origin:"));

        if (origin != "")
        {
            break;
        }

        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
    }

    string destination;

    while (true)
    {
        destination = ToCenterName(Ask("Destination:"));

        if (destination == "")
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }
        else if (destination == origin)
        {
            Console.WriteLine("Destination must be different from origin.");
        }
        else
        {
            break;
        }
    }

    string category;

    while (true)
    {
        category = Ask("Category (Express / Standard / Heavy Cargo):").ToUpperInvariant() switch
        {
            "EXPRESS" => "Express",
            "STANDARD" => "Standard",
            "HEAVY CARGO" => "Heavy Cargo",
            _ => ""
        };

        if (category != "")
        {
            break;
        }

        Console.WriteLine("Unknown category.");
    }

    // Task 04
    TimeZoneInfo originZone = TimeZoneInfo.FindSystemTimeZoneById(ToTimeZoneId(origin));
    DateTime registrationLocal;

    while (true)
    {
        string dateText = Ask("Registration date (yyyy-MM-dd):");
        string timeText = Ask("Registration time (HH:mm):");

        bool isDateValid = DateOnly.TryParseExact(dateText, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);

        bool isTimeValid = TimeOnly.TryParseExact(timeText, "HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly time);

        // Years 1 and 9999 are rejected so later date math cannot overflow.
        if (!isDateValid || !isTimeValid || date.Year == 1 || date.Year == 9999)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        registrationLocal = date.ToDateTime(time);

        if (originZone.IsInvalidTime(registrationLocal))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
        }
        else if (originZone.IsAmbiguousTime(registrationLocal))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
        }
        else
        {
            break;
        }
    }

    // Task 05
    TimeOnly opening = GetOpeningTime(origin);
    TimeOnly cutoff = GetCutoffTime(origin);
    DateOnly registrationDate = DateOnly.FromDateTime(registrationLocal);
    TimeOnly registrationTime = TimeOnly.FromDateTime(registrationLocal);
    bool isWorkingDay = IsWorkingDay(origin, registrationDate.DayOfWeek);
    DateTime dispatchLocal;

    if (isWorkingDay && registrationTime < opening)
    {
        dispatchLocal = registrationDate.ToDateTime(opening);
    }
    else if (isWorkingDay && registrationTime <= cutoff)
    {
        dispatchLocal = registrationLocal;
    }
    else
    {
        DateOnly nextDay = registrationDate.AddDays(1);

        while (!IsWorkingDay(origin, nextDay.DayOfWeek))
        {
            nextDay = nextDay.AddDays(1);
        }

        dispatchLocal = nextDay.ToDateTime(opening);
    }

    DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(dispatchLocal, originZone);
    TimeZoneInfo destinationZone = TimeZoneInfo.FindSystemTimeZoneById(ToTimeZoneId(destination));
    DateTime dispatchDestination = TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destinationZone);

    // Task 06
    int deliveryDays = category switch
    {
        "Express" => 1,
        "Standard" => 3,
        _ => 5
    };

    DateOnly deadlineDate = DateOnly.FromDateTime(dispatchDestination);
    int countedDays = 0;

    while (countedDays < deliveryDays)
    {
        deadlineDate = deadlineDate.AddDays(1);

        if (IsWorkingDay(destination, deadlineDate.DayOfWeek))
        {
            countedDays++;
        }
    }

    DateTime deadlineLocal = deadlineDate.ToDateTime(GetClosingTime(destination));
    DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(deadlineLocal, destinationZone);

    // Task 07
    bool isDelivered;
    DateTime deliveryLocal = default;
    DateTime deliveryUtc = default;

    while (true)
    {
        isDelivered = AskYesNo("Delivered? (Y/N):");

        // A shipment that has not left yet cannot have a delivery time.
        if (isDelivered && dispatchUtc > nowUtc)
        {
            Console.WriteLine("Delivery time is not possible.");
            continue;
        }

        break;
    }

    while (isDelivered)
    {
        bool isFormatValid = DateTime.TryParseExact(Ask("Actual delivery (yyyy-MM-dd HH:mm):"),
            "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out deliveryLocal);

        if (!isFormatValid || deliveryLocal.Year == 1 || deliveryLocal.Year == 9999
            || destinationZone.IsInvalidTime(deliveryLocal))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        deliveryUtc = TimeZoneInfo.ConvertTimeToUtc(deliveryLocal, destinationZone);

        if (deliveryUtc < dispatchUtc || deliveryUtc > nowUtc)
        {
            Console.WriteLine("Delivery time is not possible.");
            continue;
        }

        break;
    }

    string status;
    TimeSpan tripTime = TimeSpan.Zero;

    if (isDelivered)
    {
        tripTime = deliveryUtc - dispatchUtc;
        status = deliveryUtc <= deadlineUtc ? "Delivered on Time" : "Delivered Late";
    }
    else if (dispatchUtc > nowUtc)
    {
        status = "Scheduled";
    }
    else if (nowUtc <= deadlineUtc)
    {
        status = "In Transit";
    }
    else
    {
        status = "Overdue";
    }

    // Task 08
    const int ReportWidth = 16;
    string doubleLine = new string('=', 40);
    StringBuilder report = new StringBuilder();

    report.AppendLine(doubleLine);
    report.Append(' ', 12).AppendLine("SHIPMENT REPORT");
    report.AppendLine(doubleLine);
    AddLine(report, "Reference", reference, ReportWidth);
    AddLine(report, "Customer", customerName, ReportWidth);
    AddLine(report, "Route", $"{origin} to {destination}", ReportWidth);
    AddLine(report, "Category", category, ReportWidth);
    report.AppendLine();
    AddLine(report, "Registered", $"{registrationLocal:yyyy-MM-dd HH:mm} ({origin})", ReportWidth);
    AddLine(report, "Dispatch", $"{dispatchLocal:yyyy-MM-dd HH:mm} ({origin})", ReportWidth);
    AddLine(report, "Dispatch UTC", $"{dispatchUtc:yyyy-MM-dd HH:mm} UTC", ReportWidth);
    AddLine(report, "Destination Time", $"{dispatchDestination:yyyy-MM-dd HH:mm} ({destination})", ReportWidth);
    AddLine(report, "Deadline", $"{deadlineLocal:yyyy-MM-dd HH:mm} ({destination})", ReportWidth);
    report.AppendLine();

    if (isDelivered)
    {
        AddLine(report, "Delivered", $"{deliveryLocal:yyyy-MM-dd HH:mm} ({destination})", ReportWidth);
        AddLine(report, "Trip Time", FormatDuration(tripTime), ReportWidth);
    }
    else
    {
        AddLine(report, "Delivered", "not delivered yet", ReportWidth);
    }

    AddLine(report, "Status", status, ReportWidth);
    report.AppendLine(doubleLine);
    Console.Write(report.ToString());

    // Task 09: add this shipment to the day
    shipmentCount++;
    dayList.AppendLine($"{shipmentCount}. {reference} | {customerName} | {origin} to {destination} | {status}");

    if (isDelivered)
    {
        totalTripTime += tripTime;
    }

    switch (status)
    {
        case "Scheduled": scheduledCount++; break;
        case "In Transit": inTransitCount++; break;
        case "Overdue": overdueCount++; break;
        case "Delivered on Time": onTimeCount++; break;
        default: lateCount++; break;
    }

    processAnother = AskYesNo("Process another shipment? (Y/N):");
}

// Task 09: end of day list
const int SummaryWidth = 17;
int deliveredCount = onTimeCount + lateCount;
string average = deliveredCount == 0
    ? "N/A"
    : FormatDuration(totalTripTime / deliveredCount);

dayList.Insert(0, $"SHIPMENTS TODAY: {shipmentCount}{Environment.NewLine}");
dayList.AppendLine();
AddLine(dayList, "Scheduled", $"{scheduledCount}", SummaryWidth);
AddLine(dayList, "In Transit", $"{inTransitCount}", SummaryWidth);
AddLine(dayList, "Overdue", $"{overdueCount}", SummaryWidth);
AddLine(dayList, "Delivered on Time", $"{onTimeCount}", SummaryWidth);
AddLine(dayList, "Delivered Late", $"{lateCount}", SummaryWidth);
AddLine(dayList, "Average trip time", average, SummaryWidth);
Console.Write(dayList.ToString());

// Helper methods
static string Ask(string question)
{
    Console.Write($"{question} ");
    string? input = Console.ReadLine();

    // null means the input stream was closed, so there is nothing left to ask.
    if (input == null)
    {
        Environment.Exit(0);
    }

    return input.Trim();
}

static bool AskYesNo(string question)
{
    while (true)
    {
        string answer = Ask(question).ToUpperInvariant();

        if (answer == "Y" || answer == "N")
        {
            return answer == "Y";
        }
    }
}

static void AddLine(StringBuilder builder, string label, string value, int width)
{
    builder.Append(label.PadRight(width)).Append(" : ").AppendLine(value);
}

static string FormatDuration(TimeSpan duration)
{
    return $"{Plural(duration.Days, "day")}, {Plural(duration.Hours, "hour")}, {Plural(duration.Minutes, "minute")}";
}

static string Plural(int number, string word)
{
    return number == 1 ? $"{number} {word}" : $"{number} {word}s";
}

static string ToCenterName(string input)
{
    return input.ToUpperInvariant() switch
    {
        "BERLIN" => "Berlin",
        "CAIRO" => "Cairo",
        "DUBAI" => "Dubai",
        _ => ""
    };
}

static string ToTimeZoneId(string center)
{
    return center switch
    {
        "Berlin" => "Europe/Berlin",
        "Cairo" => "Africa/Cairo",
        _ => "Asia/Dubai"
    };
}

static bool IsWorkingDay(string center, DayOfWeek day)
{
    return center switch
    {
        "Berlin" => day != DayOfWeek.Saturday && day != DayOfWeek.Sunday,
        "Cairo" => day != DayOfWeek.Friday && day != DayOfWeek.Saturday,
        _ => day != DayOfWeek.Sunday
    };
}

static TimeOnly GetOpeningTime(string center)
{
    return center == "Cairo" ? new TimeOnly(9, 0) : new TimeOnly(8, 0);
}

static TimeOnly GetCutoffTime(string center)
{
    return center switch
    {
        "Berlin" => new TimeOnly(15, 0),
        "Cairo" => new TimeOnly(14, 0),
        _ => new TimeOnly(16, 0)
    };
}

static TimeOnly GetClosingTime(string center)
{
    return center switch
    {
        "Berlin" => new TimeOnly(17, 0),
        "Cairo" => new TimeOnly(16, 0),
        _ => new TimeOnly(18, 0)
    };
}
