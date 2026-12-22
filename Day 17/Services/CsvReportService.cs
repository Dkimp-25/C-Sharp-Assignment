
namespace Day_17_HealthcareReporting.Services;

public static class CsvReportService
{
    public static void GenerateSummary(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("CSV file not found: " + path);
            return;
        }

        var lines = File.ReadAllLines(path).Skip(1);

        var patients = lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Split(','))
            .Where(data => data.Length == 4)
            .Select(data => new
            {
                Name = data[1],
                Age = int.TryParse(data[2], out int age) ? age : -1,
                Department = data[3]
            })
            .Where(p => p.Age is >= 0 and <= 120)
            .ToList();

        Console.WriteLine($"Total Patients: {patients.Count}");

        if (patients.Count > 0)
            Console.WriteLine($"Average Age: {patients.Average(p => p.Age):F2}");

        Console.WriteLine("\nDepartment-wise Count:");

        foreach (var group in patients.GroupBy(p => p.Department))
            Console.WriteLine($"{group.Key}: {group.Count()}");

        Console.WriteLine("\nCSV limitation: Simple comma splitting does not support quoted commas or multiline fields.");
    }
}
