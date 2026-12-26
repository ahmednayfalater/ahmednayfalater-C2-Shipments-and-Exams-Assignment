using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Task 10
string examTitle;

while (true)
{
    examTitle = Ask("Exam title:");

    if (examTitle != "")
    {
        break;
    }

    Console.WriteLine("Title cannot be empty.");
}

TimeZoneInfo germanyZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
DateTime startGermany;

while (true)
{
    string dateText = Ask("Exam date in Germany (yyyy-MM-dd):");
    string timeText = Ask("Exam time in Germany (HH:mm):");

    bool isDateValid = DateOnly.TryParseExact(dateText, "yyyy-MM-dd",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);

    bool isTimeValid = TimeOnly.TryParseExact(timeText, "HH:mm",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly time);

    // Very early and very late years are rejected so date math cannot overflow.
    if (!isDateValid || !isTimeValid || date.Year == 1 || date.Year >= 9997)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    startGermany = date.ToDateTime(time);

    if (germanyZone.IsInvalidTime(startGermany))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
    }
    else if (germanyZone.IsAmbiguousTime(startGermany))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
    }
    else
    {
        break;
    }
}

int duration;

while (true)
{
    bool isNumber = int.TryParse(Ask("Duration in minutes (1-480):"),
        NumberStyles.None, CultureInfo.InvariantCulture, out duration);

    if (isNumber && duration >= 1 && duration <= 480)
    {
        break;
    }

    Console.WriteLine("Invalid duration.");
}

DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(startGermany, germanyZone);
DateTime endUtc = startUtc.AddMinutes(duration);
DateTime endGermany = TimeZoneInfo.ConvertTimeFromUtc(endUtc, germanyZone);
DateTime loginOpensUtc = startUtc.AddMinutes(-30);
DateTime loginClosesUtc = startUtc.AddMinutes(15);

// Task 11
string answerKey;

while (true)
{
    answerKey = Ask("Answer key:").Replace(" ", "").ToUpperInvariant();

    if (answerKey.Length > 0 && ContainsOnly(answerKey, "ABCD"))
    {
        break;
    }

    Console.WriteLine("Invalid answer key. Use the letters A to D only.");
}

// Task 10: official times
const int ExamWidth = 13;
Console.WriteLine($"{"Exam",-ExamWidth} : {examTitle}");
Console.WriteLine($"{"Germany",-ExamWidth} : {startGermany:yyyy-MM-dd HH:mm} to {endGermany:yyyy-MM-dd HH:mm}");
Console.WriteLine($"{"UTC",-ExamWidth} : {startUtc:yyyy-MM-dd HH:mm} to {endUtc:yyyy-MM-dd HH:mm}");
Console.WriteLine($"{"Login opens",-ExamWidth} : {loginOpensUtc:yyyy-MM-dd HH:mm} UTC");
Console.WriteLine($"{"Login closes",-ExamWidth} : {loginClosesUtc:yyyy-MM-dd HH:mm} UTC");

// Task 17: the counter lives for the whole day
int certificateCounter = 0;

// Task 18: values that live for the whole day
StringBuilder dayList = new StringBuilder();
int candidateCount = 0;
int acceptedCount = 0;
int rejectedCount = 0;
int passedCount = 0;
int failedCount = 0;
int invalidCount = 0;
double totalScore = 0;
double highestScore = 0;
bool processAnother = true;

while (processAnother)
{
    // Task 12
    string candidateName;

    while (true)
    {
        candidateName = CleanName(Ask("Candidate full name:"));

        // A space means there are at least two words.
        if (candidateName.Contains(' '))
        {
            break;
        }

        Console.WriteLine("Invalid name. Enter first and last name, letters only.");
    }

    string location;
    string zoneId;

    while (true)
    {
        string choice = Ask("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York):");

        (location, zoneId) = choice switch
        {
            "1" => ("Germany", "Europe/Berlin"),
            "2" => ("Egypt", "Africa/Cairo"),
            "3" => ("UAE", "Asia/Dubai"),
            "4" => ("New York", "America/New_York"),
            _ => ("", "")
        };

        if (location != "")
        {
            break;
        }

        Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
    }

    TimeZoneInfo candidateZone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
    DateTimeOffset localStart = TimeZoneInfo.ConvertTime(new DateTimeOffset(startUtc), candidateZone);
    DateTimeOffset localEnd = TimeZoneInfo.ConvertTime(new DateTimeOffset(endUtc), candidateZone);

    Console.WriteLine($"Local exam start: {localStart:yyyy-MM-dd HH:mm zzz}");
    Console.WriteLine($"Local exam end  : {localEnd:yyyy-MM-dd HH:mm zzz}");

    // Task 13
    DateTime loginUtc = ReadUtcTime("Local login time (yyyy-MM-dd HH:mm):", candidateZone);
    DateTime candidateStartUtc = loginUtc > startUtc ? loginUtc : startUtc;
    bool isAccepted = false;
    string decision;

    if (loginUtc < loginOpensUtc)
    {
        decision = "Rejected: too early";
    }
    else if (loginUtc > loginClosesUtc || loginUtc > endUtc)
    {
        decision = "Rejected: too late";
    }
    else
    {
        isAccepted = true;

        if (loginUtc < startUtc)
        {
            decision = $"Accepted, wait {(int)(startUtc - loginUtc).TotalMinutes} minutes";
        }
        else if (loginUtc == startUtc)
        {
            decision = "Accepted on time";
        }
        else
        {
            decision = $"Accepted late by {(int)(loginUtc - startUtc).TotalMinutes} minutes";
        }
    }

    Console.WriteLine(decision);
    string dayResult = decision;

    if (isAccepted)
    {
        acceptedCount++;
        Console.WriteLine($"Available exam time: {(int)(endUtc - candidateStartUtc).TotalMinutes} minutes");

        // Task 14
        DateTime submissionUtc = ReadUtcTime("Local submission time (yyyy-MM-dd HH:mm):", candidateZone);

        if (submissionUtc < candidateStartUtc || submissionUtc > endUtc)
        {
            dayResult = "Submission rejected: outside the allowed time";
            Console.WriteLine(dayResult);
            invalidCount++;
        }
        else
        {
            string answers;

            while (true)
            {
                answers = Ask("Answers (A-D, - for blank):").Replace(" ", "").ToUpperInvariant();

                if (answers.Length == answerKey.Length && ContainsOnly(answers, "ABCD-"))
                {
                    break;
                }

                Console.WriteLine("Invalid answers. Use A to D, or - for a blank.");
            }

            // Task 15
            StringBuilder marking = new StringBuilder();
            int correct = 0;

            for (int i = 0; i < answerKey.Length; i++)
            {
                if (answers[i] == answerKey[i])
                {
                    marking.Append('+');
                    correct++;
                }
                else if (answers[i] == '-')
                {
                    marking.Append('-');
                }
                else
                {
                    marking.Append('x');
                }
            }

            double score = correct * 100.0 / answerKey.Length;

            string grade = score switch
            {
                >= 90 => "Excellent",
                >= 80 => "Very Good",
                >= 70 => "Good",
                >= 60 => "Pass",
                _ => "Fail"
            };

            // Task 16
            const int ResultWidth = 14;
            string doubleLine = new string('=', 40);
            StringBuilder result = new StringBuilder();

            result.AppendLine(doubleLine);
            result.Append(' ', 14).AppendLine("EXAM RESULT");
            result.AppendLine(doubleLine);
            AddLine(result, "Candidate", candidateName, ResultWidth);
            AddLine(result, "Exam", examTitle, ResultWidth);
            AddLine(result, "Location", location, ResultWidth);
            AddLine(result, "Used time", $"{(int)(submissionUtc - candidateStartUtc).TotalMinutes} minutes", ResultWidth);
            result.AppendLine();
            AddLine(result, "Answer key", answerKey, ResultWidth);
            AddLine(result, "Your answers", answers, ResultWidth);
            AddLine(result, "Marking", marking.ToString(), ResultWidth);
            AddLine(result, "Correct", $"{correct} of {answerKey.Length}", ResultWidth);
            AddLine(result, "Score", $"{score:F2}%", ResultWidth);
            AddLine(result, "Grade", grade, ResultWidth);
            result.AppendLine(doubleLine);
            Console.Write(result.ToString());

            dayResult = $"{grade} {score:F2}%";
            totalScore += score;

            if (score > highestScore)
            {
                highestScore = score;
            }

            // Task 17
            if (score >= 60)
            {
                passedCount++;
                certificateCounter++;

                DateTime issueDate = TimeZoneInfo.ConvertTimeFromUtc(submissionUtc, germanyZone);
                char firstInitial = candidateName[0];
                char lastInitial = candidateName[candidateName.LastIndexOf(' ') + 1];
                string number = $"CERT-{issueDate:yyyyMMdd}-{firstInitial}{lastInitial}-{certificateCounter:D4}";

                StringBuilder certificate = new StringBuilder();
                certificate.AppendLine("Certificate {NUMBER}");
                certificate.AppendLine("This certifies that {NAME} passed {EXAM}");
                certificate.AppendLine("with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");

                certificate.Replace("{NUMBER}", number);
                certificate.Replace("{NAME}", candidateName);
                certificate.Replace("{EXAM}", examTitle);
                certificate.Replace("{GRADE}", grade);
                certificate.Replace("{DATE}", $"{issueDate:yyyy-MM-dd}");
                certificate.Replace("{EXPIRY}", $"{issueDate.AddYears(2):yyyy-MM-dd}");
                Console.Write(certificate.ToString());
            }
            else
            {
                failedCount++;
            }
        }
    }
    else
    {
        rejectedCount++;
    }

    // Task 18: add this candidate to the day
    candidateCount++;
    dayList.AppendLine($"{candidateCount}. {candidateName} | {location} | {dayResult}");

    processAnother = AskYesNo("Process another candidate? (Y/N):");
}

// Task 18: end of day list
const int SummaryWidth = 19;
int scoredCount = passedCount + failedCount;
string average = scoredCount == 0 ? "N/A" : $"{totalScore / scoredCount:F2}%";
string highest = scoredCount == 0 ? "N/A" : $"{highestScore:F2}%";

dayList.Insert(0, $"CANDIDATES TODAY: {candidateCount}{Environment.NewLine}");
dayList.AppendLine();
AddLine(dayList, "Accepted", $"{acceptedCount}", SummaryWidth);
AddLine(dayList, "Rejected", $"{rejectedCount}", SummaryWidth);
AddLine(dayList, "Passed", $"{passedCount}", SummaryWidth);
AddLine(dayList, "Failed", $"{failedCount}", SummaryWidth);
AddLine(dayList, "Invalid submission", $"{invalidCount}", SummaryWidth);
AddLine(dayList, "Average score", average, SummaryWidth);
AddLine(dayList, "Highest score", highest, SummaryWidth);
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

static DateTime ReadUtcTime(string question, TimeZoneInfo zone)
{
    while (true)
    {
        bool isValid = DateTime.TryParseExact(Ask(question), "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime local);

        if (!isValid || local.Year == 1 || local.Year == 9999)
        {
            Console.WriteLine("Invalid date or time.");
        }
        else if (zone.IsInvalidTime(local))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
        }
        else if (zone.IsAmbiguousTime(local))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
        }
        else
        {
            return TimeZoneInfo.ConvertTimeToUtc(local, zone);
        }
    }
}

// Returns the clean name, or an empty text when the input is not a valid name.
static string CleanName(string input)
{
    StringBuilder name = new StringBuilder();
    bool startOfWord = true;

    for (int i = 0; i < input.Length; i++)
    {
        char c = input[i];

        if (c == ' ')
        {
            startOfWord = true;
        }
        else if (!char.IsLetter(c))
        {
            return "";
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

    return name.ToString();
}

static bool ContainsOnly(string text, string allowed)
{
    for (int i = 0; i < text.Length; i++)
    {
        if (allowed.IndexOf(text[i]) < 0)
        {
            return false;
        }
    }

    return true;
}

static void AddLine(StringBuilder builder, string label, string value, int width)
{
    builder.Append(label.PadRight(width)).Append(" : ").AppendLine(value);
}
