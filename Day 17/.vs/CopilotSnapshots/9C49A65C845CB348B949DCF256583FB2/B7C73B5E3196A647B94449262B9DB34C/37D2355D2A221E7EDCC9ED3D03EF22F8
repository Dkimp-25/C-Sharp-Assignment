// This file-based sample uses a provided CSV path so it works from any current directory.
using System.Globalization;

// Require one CSV input to make the data source explicit and reproducible.
if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --file HealthcareCsvApp.cs -- <patients.csv>");
    return 2;
}

string filePath = Path.GetFullPath(args[0]);
if (!File.Exists(filePath))
{
    Console.Error.WriteLine($"CSV file not found: {filePath}");
    return 1;
}

string[] lines;
try
{
    lines = File.ReadAllLines(filePath);
}
catch (IOException exception)
{
    Console.Error.WriteLine($"Could not read CSV file: {exception.Message}");
    return 1;
}
catch (UnauthorizedAccessException exception)
{
    Console.Error.WriteLine($"Access denied for CSV file: {exception.Message}");
    return 1;
}

string[] expectedHeader = ["PatientId", "Name", "Age", "Department"];
if (lines.Length == 0 || !lines[0].Split(',').Select(value => value.Trim()).SequenceEqual(expectedHeader))
{
    Console.Error.WriteLine("CSV header must be: PatientId,Name,Age,Department");
    return 1;
}

List<(int PatientId, string Name, int Age, string Department)> patients = [];
for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
{
    if (string.IsNullOrWhiteSpace(lines[lineIndex]))
    {
        continue;
    }

    string[] data = lines[lineIndex].Split(',').Select(value => value.Trim()).ToArray();
    if (data.Length != 4 ||
        !int.TryParse(data[0], NumberStyles.None, CultureInfo.InvariantCulture, out int patientId) || patientId <= 0 ||
        string.IsNullOrWhiteSpace(data[1]) ||
        !int.TryParse(data[2], NumberStyles.None, CultureInfo.InvariantCulture, out int age) || age is < 0 or > 120 ||
        string.IsNullOrWhiteSpace(data[3]))
    {
        Console.Error.WriteLine($"Invalid patient record on CSV line {lineIndex + 1}.");
        return 1;
    }

    patients.Add((patientId, data[1], age, data[3]));
}

Console.WriteLine("HEALTHCARE CSV REPORT");
Console.WriteLine("=====================");

Console.WriteLine($"Total Patients: {patients.Count}");

if (patients.Count > 0)
{
    double averageAge = patients.Average(p => p.Age);

    Console.WriteLine($"Average Age: {averageAge:F2}");

    Console.WriteLine("\nDepartment-wise Patient Count:");

    foreach (var department in patients.GroupBy(p => p.Department))
    {
        Console.WriteLine(
            $"{department.Key}: {department.Count()}");
    }

    Console.WriteLine("\nSenior Patients (Age >= 60):");

    foreach (var patient in patients.Where(p => p.Age >= 60))
    {
        Console.WriteLine(
            $"{patient.Name} - Age: {patient.Age}");
    }
}
else
{
    Console.WriteLine("No patient records available.");
}

// Report success after the CSV summary has completed.
return 0;
