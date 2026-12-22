using Day_17_HealthcareReporting.Models;

namespace Day_17_HealthcareReporting.Services;

// C# 14 extension members keep report-oriented helpers outside the Patient model.
public static class PatientExtensions
{
    extension(Patient patient)
    {
        public bool IsSenior => patient.Age >= 65;

        public string GetPatientDescription() =>
            $"{patient.Name} (Age: {patient.Age}, Department: {patient.Department})";
    }
}
