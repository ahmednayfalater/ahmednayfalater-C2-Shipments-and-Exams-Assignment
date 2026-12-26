// Task 01
using System.Text;
using System.Globalization;


CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string reference;

while (true)
{
    Console.Write("Shipment reference: ");
    reference = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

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

Console.WriteLine(reference); // temporary: for testing only



// Task 02
string customerName;

while (true)
{
    Console.Write("Customer name: ");
    string input = (Console.ReadLine() ?? "").Trim();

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

Console.WriteLine($"[{customerName}]"); // temporary: for testing only



// Task 03
string origin;

while (true)
{
    Console.Write("Origin: ");
    origin = ToCenterName(Console.ReadLine() ?? "");

    if (origin != "")
    {
        break;
    }

    Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
}

string destination;

while (true)
{
    Console.Write("Destination: ");
    destination = ToCenterName(Console.ReadLine() ?? "");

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
    Console.Write("Category (Express / Standard / Heavy Cargo): ");

    category = (Console.ReadLine() ?? "").Trim().ToUpperInvariant() switch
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

Console.WriteLine($"[{origin} -> {destination}, {category}]"); // temporary

static string ToCenterName(string input)
{
    return input.Trim().ToUpperInvariant() switch
    {
        "BERLIN" => "Berlin",
        "CAIRO" => "Cairo",
        "DUBAI" => "Dubai",
        _ => ""
    };
}


// Task 04
TimeZoneInfo originZone = TimeZoneInfo.FindSystemTimeZoneById(ToTimeZoneId(origin));
DateTime registrationLocal;

while (true)
{
    Console.Write("Registration date (yyyy-MM-dd): ");
    string dateText = (Console.ReadLine() ?? "").Trim();

    Console.Write("Registration time (HH:mm): ");
    string timeText = (Console.ReadLine() ?? "").Trim();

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

DateTime registrationUtc = TimeZoneInfo.ConvertTimeToUtc(registrationLocal, originZone);

// temporary
Console.WriteLine($"[local {registrationLocal:yyyy-MM-dd HH:mm} | UTC {registrationUtc:yyyy-MM-dd HH:mm}]");

static string ToTimeZoneId(string center)
{
    return center switch
    {
        "Berlin" => "Europe/Berlin",
        "Cairo" => "Africa/Cairo",
        _ => "Asia/Dubai"
    };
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

// temporary
Console.WriteLine($"[dispatch {dispatchLocal:yyyy-MM-dd HH:mm} | UTC {dispatchUtc:HH:mm} | destination {dispatchDestination:HH:mm}]");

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

// temporary
Console.WriteLine($"[deadline {deadlineLocal:yyyy-MM-dd HH:mm} ({destination}) | UTC {deadlineUtc:yyyy-MM-dd HH:mm}]");

static TimeOnly GetClosingTime(string center)
{
    return center switch
    {
        "Berlin" => new TimeOnly(17, 0),
        "Cairo" => new TimeOnly(16, 0),
        _ => new TimeOnly(18, 0)
    };
}