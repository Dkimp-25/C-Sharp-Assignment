using Microsoft.Extensions.Logging;

namespace Day13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create ILogger object in Main
            using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());
            ILogger logger = factory.CreateLogger<Program>();

            // --- TASK 1: Equality Comparison (Positional Record vs Readonly Struct) ---
            var rec1 = new AttendanceRecord("Arun", 18, 20);
            var rec2 = new AttendanceRecord("Arun", 18, 20);
            Console.WriteLine($"Record Equality (rec1 == rec2)        : {rec1 == rec2}");

            var dur1 = new Duration(8);
            var dur2 = new Duration(8);
            Console.WriteLine($"Readonly Struct Equality (dur1.Equals) : {dur1.Equals(dur2)}");

            // --- TASK 2 & 3: Valid Attendance + Partial Class Report ---
            try
            {
                double pct = AttendanceValidator.CalculatePercentage(rec1);
                logger.LogInformation("Valid attendance calculated for {Name}: {Percentage}%", rec1.TraineeName, pct);

                var report = new AttendanceReport
                {
                    BatchName = "C# Enterprise Batch",
                    AttendancePercentage = pct
                };
                report.PrintSummary();
            }
            catch (InvalidAttendanceException ex)
            {
                logger.LogError(ex, "Error: {Message} | Inner: {InnerMessage}", ex.Message, ex.InnerException?.Message);
            }

            // --- TASK 4: Bad Data -> Guard Class -> InnerException -> ILogger ---
            var badRecord = new AttendanceRecord("Bala", 25, 20); // Invalid: 25 > 20
            try
            {
                AttendanceValidator.CalculatePercentage(badRecord);
            }
            catch (InvalidAttendanceException ex)
            {
                logger.LogError(ex, "Custom Exception: {Message} | Inner Exception: {InnerMessage}",
                    ex.Message, ex.InnerException?.Message);
            }
            // --- TASK 5: Covariance (out) & Contravariance (in) ---

            // 1. COVARIANCE (IEnumerable<out T>): Derived -> Base
            // A list of Trainees (Derived) can be assigned to IEnumerable<Person> (Base)
            List<Trainee> trainees = new()
{
    new Trainee { Name = "Arun", Batch = "C# Batch" },
    new Trainee { Name = "Divya", Batch = "SQL Batch" }
};

            IEnumerable<Person> people = trainees; // Allowed because of 'out T' (Read-only output)
            foreach (Person p in people)
            {
                Console.WriteLine($"[Covariance] Person Name: {p.Name}");
            }

            // 2. CONTRAVARIANCE (Action<in T>): Base -> Derived
            // An Action accepting Person (Base) can be assigned to Action<Trainee> (Derived)
            Action<Person> logPerson = p => Console.WriteLine($"[Contravariance] Logging: {p.Name}");

            Action<Trainee> logTrainee = logPerson; // Allowed because of 'in T' (Input parameter)
            logTrainee(trainees[0]);
        }
    }
}
