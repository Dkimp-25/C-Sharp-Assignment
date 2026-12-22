
namespace Day11
{
    internal class Applicant
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required string Role { get; init; }
        public int? PriorClaims { get; set; }

        public int Experience { get; init; }
    }
    
    internal record ApplicantRecord
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required string Role { get; init; }
        public int? PriorClaims { get; set; }
        public int Experience { get; init; }
    }

    internal class Program
    {
        static void task1BMI()
        {
            Console.WriteLine("Task 1: BMI Calculator");
            Console.Write("Enter your weight (kg): ");
            double weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter your height (m): ");
            double height = Convert.ToDouble(Console.ReadLine());

            double bmi = weight / (height * height);

            Console.WriteLine($"BMI: {bmi}");

            switch (bmi)
            {
                case < 18.5:
                    Console.WriteLine("Underweight");
                    break;
                case >= 18.5 and < 25:
                    Console.WriteLine("Normal weight");
                    break;
                case >= 25 and < 30:
                    Console.WriteLine("Overweight");
                    break;
                case >= 30:
                    Console.WriteLine("Obese");
                    break;
                default:
                    Console.WriteLine("Invalid BMI");
                    break;
            }
            Console.WriteLine("\n");
        }
        static void ChangeValue(ref int num)
        {
            num = 50;
        }

        static void task2Record()
        {
            Console.WriteLine("Task 2: Record Example");
            Applicant a1 = new Applicant
            {
                Id = 101,
                Name = "Madhesh",
                Role = "Developer",
                PriorClaims = 2,
                Experience = 2
            };

            ApplicantRecord a2 = new ApplicantRecord
            {
                Id = 101,
                Name = "Madhesh",
                Role = "Developer",
                PriorClaims = 2,
                Experience = 2
            };

            Console.WriteLine("Class Output:");
            Console.WriteLine(a1);

            Console.WriteLine("\nRecord Output:");
            Console.WriteLine(a2);

            Console.WriteLine("\n");
        }
        static void task3Coalesce()
        {
            Console.WriteLine("Task 3: Coalesce Operator");
            Applicant applicant = new Applicant
            {
                Id = 101,
                Name = "Madhesh",
                Role = "Developer",
                PriorClaims = null,
                Experience = 2
            };

            int claims = applicant.PriorClaims ?? 0;

            Console.WriteLine($"Prior Claims: {claims}");

            applicant.PriorClaims ??= 1;

            Console.WriteLine($"Updated Claims: {applicant.PriorClaims}");

            applicant.PriorClaims ??= 5;

            Console.WriteLine($"Final Claims: {applicant.PriorClaims}");
        }
        static void task4(string[] args)
        {
            Console.WriteLine("Task 4: Batch Processing");
            string fileName = args.Length > 0 ? args[0] : "No file provided";
            string validationMode = args.Length > 1 ? args[1].ToLower() : "No validation mode provided";
            Console.WriteLine($"Batch File: {fileName}");
            Console.WriteLine($"Validation Mode: {validationMode}");

            Applicant[] applicants = new Applicant[8];
            for (int i = 1; i <= 8; i++)
            {
                Console.WriteLine($"\nEnter Applicant {i} Details");

                Console.Write("Enter ID: ");Console.Write("Enter ID: ");
while (!int.TryParse(Console.ReadLine(), out int id))
{
    Console.Write("Invalid ID. Enter a valid integer: ");
}Console.Write("Enter ID: ");
while (!int.TryParse(Console.ReadLine(), out int id))
{
    Console.Write("Invalid ID. Enter a valid integer: ");
}
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Enter Role: ");
                string role = Console.ReadLine() ?? "";

                Console.Write("Enter Experience: ");
                int experience = Convert.ToInt32(Console.ReadLine());

                Applicant applicant = new Applicant
                {
                    Id = id,
                    Name = name,
                    Role = role,
                    PriorClaims = null,
                    Experience = experience
                };
                applicants[i - 1] = applicant;
            }
            Console.WriteLine("\nApplicant Details:");
            foreach (Applicant applicant in applicants)
            {
                Console.WriteLine(applicant.ToString());
            }
        }
        static void task5Ref()
        {
            Console.WriteLine("Task 5: Reference Types");
            int a = 10;
            int b = a;
            b = 20;
            Console.WriteLine("VALUE TYPE");
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            int x = 10;
            ChangeValue(ref x);
            Console.WriteLine("\nVALUE TYPE USING REF");
            Console.WriteLine($"x = {x}");
        }

        static void Main(string[] args)
        {
            task1BMI();
            task2Record();
            task3Coalesce();
            task4(args);
            task5Ref();
        }
    }
}
