using System;
using System.Collections.Generic;
using System.Text;

namespace Day13
{
    public partial class AttendanceReport
    {
        public void PrintSummary()
        {
            string grade = GradeCalculator.GetGradeBand(AttendancePercentage);
            Console.WriteLine($"Batch: {BatchName} | Attendance: {AttendancePercentage:F1}% | Grade: {grade}");
        }
    }
}
