// Task 01
using System.Text;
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