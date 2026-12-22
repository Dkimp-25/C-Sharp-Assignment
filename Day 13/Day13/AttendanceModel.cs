using System;
using System.Collections.Generic;
using System.Text;

namespace Day13
{
    // Base class & Derived class for Variance demo
    public class Person
    {
        public string Name { get; set; } = string.Empty;
    }

    public class Trainee : Person
    {
        public string Batch { get; set; } = string.Empty;
    }
    public record AttendanceRecord(string TraineeName, int DaysPresent, int TotalDays);

    // 1B. Readonly Struct (Immutable Value Type)
    public readonly struct Duration
    {
        public int Hours { get; }
        public Duration(int hours) => Hours = hours;

        public override string ToString() => $"{Hours} hrs";
    }

    // 2. Switch Expression with Relational Patterns
    public static class GradeCalculator
    {
        public static string GetGradeBand(double percentage) => percentage switch
        {
            >= 90.0 => "A (Excellent)",
            >= 75.0 and < 90.0 => "B (Good)",
            >= 60.0 and < 75.0 => "C (Average)",
            _ => "D (Needs Improvement)"
        };
    }
}
