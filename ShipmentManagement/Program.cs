// Task 01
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