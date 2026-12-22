using Day_17_HealthcareReporting.Models;

namespace Day_17_HealthcareReporting.Services;

public partial class HealthcareReportService
{
    private readonly List<Patient> _patients;

    // C# 14 partial constructor declaration; initialization is kept in its companion partial file.
    public partial HealthcareReportService();

    public void AddPatient(Patient patient)
    {
        _patients.Add(patient);
    }

    public void GenerateReport()
    {
        Console.WriteLine("\n===== HEALTHCARE REPORT =====");

        Console.WriteLine($"Total Patients: {_patients.Count}");

        if (_patients.Count == 0)
        {
            Console.WriteLine("No patient records available.");
            return;
        }

        double averageAge = _patients.Average(p => p.Age);

        Console.WriteLine($"Average Patient Age: {averageAge:F2}");

        Console.WriteLine("\nPatient Details:");

        foreach (var patient in _patients)
        {
            Console.WriteLine(
                $"{patient.PatientId} | {patient.Name} | " +
                $"{patient.Age} | {patient.Department}");
        }
    }
}