
namespace Day_17_HealthcareReporting.Models;

public class Patient
{
    public int PatientId { get; set; }

    // C# 14 field keyword keeps validation in the property without a declared backing field.
    public required string Name
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Patient name is required.")
            : value.Trim();
    }

    public int Age
    {
        get;
        set => field = value is >= 0 and <= 120
            ? value
            : throw new ArgumentOutOfRangeException(
                nameof(value), "Age must be between 0 and 120.");
    }

    public string Department { get; set; } = string.Empty;
}
