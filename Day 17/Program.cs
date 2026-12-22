
using Day_17_HealthcareReporting.Models;
using Day_17_HealthcareReporting.Services;

Console.WriteLine("HEALTHCARE REPORTING SYSTEM");

HealthcareReportService service = new();

List<Patient> patients =
[
    new() { PatientId = 101, Name = "Laksh", Age = 65, Department = "Cardiology" },
    new() { PatientId = 102, Name = "Rocky", Age = 35, Department = "Neurology" },
    new() { PatientId = 103, Name = "Jack", Age = 72, Department = "Orthopedics" }
];

foreach (var patient in patients)
    service.AddPatient(patient);

service.GenerateReport();

Console.WriteLine("\nSenior Patient Details:");

foreach (var patient in patients.Where(p => p.IsSenior))
    Console.WriteLine(patient.GetPatientDescription());

// Task 2: CSV reporting
Console.WriteLine("\n===== CSV FILE SUMMARY =====");

string csvPath = Path.Combine(
    AppContext.BaseDirectory, "FileBasedReport", "patients.csv");

CsvReportService.GenerateSummary(csvPath);

// Task 3: Project conversion
Console.WriteLine("\n===== TASK 3: PROJECT CONVERSION =====");
Console.WriteLine("dotnet project convert .\\HealthcareCsvApp.cs --output .\\ConvertedHealthcareCsvApp");

// Task 4: AI refactoring review
Console.WriteLine("\n===== TASK 4: AI REFACTORING REVIEW =====");
Console.WriteLine("ACCEPT: Collection expressions, TryParse and extension members.");
Console.WriteLine("REJECT: Removing validation and adding unnecessary packages.");
Console.WriteLine("ACCEPT: Keep partial constructors for this feature demonstration.");

// Task 5: Feature adoption
Console.WriteLine("\n===== TASK 5: FEATURE ADOPTION =====");
Console.WriteLine("Adopted: field keyword, extension members, collection expressions, partial constructors.");
Console.WriteLine("Not adopted: partial events and unnecessary CSV libraries.");

Console.WriteLine("\nHealthcare Reporting completed successfully.");
