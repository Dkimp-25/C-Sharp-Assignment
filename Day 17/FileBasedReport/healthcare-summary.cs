#:property TargetFramework=net10.0

// File-based CSV utility: pass the input path after -- when invoking dotnet run --file.
using System.Globalization;

// Require exactly one input path so the report never silently chooses a data file.
if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run <healthcare-summary.cs> -- <patients.csv>");
    return 2;
}

// Read the simple input file and report I/O failures instead of returning a success-shaped summary.
string csvPath = Path.GetFullPath(args[0]);
string[] lines;

try
{
    lines = File.ReadAllLines(csvPath);
}
catch (IOException exception)
{
    Console.Error.WriteLine($"Could not read '{csvPath}': {exception.Message}");
    return 1;
}
catch (UnauthorizedAccessException exception)
{
    Console.Error.WriteLine($"Access denied for '{csvPath}': {exception.Message}");
    return 1;
}

// This example deliberately accepts a fixed four-column header rather than general CSV dialects.
string[] expectedHeader = ["PatientId", "Name", "Age", "Department"];
if (lines.Length == 0 || !lines[0].Split(',').Select(value => value.Trim()).SequenceEqual(expectedHeader))
{
    Console.Error.WriteLine("CSV must start with: PatientId,Name,Age,Department");
    return 1;
}

// Collect only values needed for the summary; collection expressions initialize the age list.
List<int> ages = [];
Dictionary<string, int> patientsByDepartment = new(StringComparer.OrdinalIgnoreCase);

// Validate each simple comma-separated row before adding it to the summary.
for (int index = 1; index < lines.Length; index++)
{
    if (string.IsNullOrWhiteSpace(lines[index]))
    {
        continue;
    }

    string[] columns = lines[index].Split(',').Select(value => value.Trim()).ToArray();
    if (columns.Length != 4 ||
        !int.TryParse(columns[0], NumberStyles.None, CultureInfo.InvariantCulture, out int patientId) || patientId <= 0 ||
        string.IsNullOrWhiteSpace(columns[1]) ||
        !int.TryParse(columns[2], NumberStyles.None, CultureInfo.InvariantCulture, out int age) || age is < 0 or > 120 ||
        string.IsNullOrWhiteSpace(columns[3]))
    {
        Console.Error.WriteLine($"Invalid patient record at line {index + 1}.");
        return 1;
    }

    ages.Add(age);
    patientsByDepartment[columns[3]] = patientsByDepartment.GetValueOrDefault(columns[3]) + 1;
}

// Print a deterministic summary, including an average only when records were supplied.
Console.WriteLine($"Patient records: {ages.Count}");
if (ages.Count > 0)
{
    Console.WriteLine($"Average age: {ages.Average():F2}");
}

Console.WriteLine("Patients by department:");
foreach ((string department, int count) in patientsByDepartment.OrderBy(entry => entry.Key, StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine($"  {department}: {count}");
}

return 0;
