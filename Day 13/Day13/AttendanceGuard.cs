using System;
using System.Collections.Generic;
using System.Text;

namespace Day13
{
    // 1. Custom Exception with InnerException
    public class InvalidAttendanceException : Exception
    {
        public InvalidAttendanceException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    // 2. Simple Reusable Guard Class
    public static class Guard
    {
        public static void AgainstNullOrWhiteSpace(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{paramName} cannot be empty.", paramName);
        }

        public static void AgainstOutOfRange(int value, int min, int max, string paramName)
        {
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(paramName, $"{paramName} must be between {min} and {max}.");
        }
    }

    // 3. Validator using Guard Class & Wrapping InnerException
    public static class AttendanceValidator
    {
        public static double CalculatePercentage(AttendanceRecord record)
        {
            try
            {
                Guard.AgainstNullOrWhiteSpace(record.TraineeName, nameof(record.TraineeName));
                Guard.AgainstOutOfRange(record.TotalDays, 1, 365, nameof(record.TotalDays));
                Guard.AgainstOutOfRange(record.DaysPresent, 0, record.TotalDays, nameof(record.DaysPresent));

                return (record.DaysPresent * 100.0) / record.TotalDays;
            }
            catch (Exception ex)
            {
                // Original guard exception becomes InnerException
                throw new InvalidAttendanceException(
                    $"Attendance validation failed for trainee '{record.TraineeName}'.", ex);
            }
        }
    }
}
