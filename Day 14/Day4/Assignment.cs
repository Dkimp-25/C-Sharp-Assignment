using System.Collections.Immutable;
 using System.Text.Json;

namespace Day4;
class Assignment
{
    public static void Task1()
    {
        PriorityQueue<Learner, (int, DateTime)> waitlist = new();

        waitlist.Enqueue(
            new Learner { Id = 1, Name = "Arun", Age = 22, Course = "C#", RegistrationTime = new DateTime(2026, 12, 1, 9, 0, 0) },
            (2, new DateTime(2026, 12, 1, 9, 0, 0))
        );

        waitlist.Enqueue(
            new Learner { Id = 2, Name = "Madhesh", Age = 21, Course = "Java", RegistrationTime = new DateTime(2026, 12, 1, 10, 0, 0) },
            (1, new DateTime(2026, 12, 1, 10, 0, 0))
        );

        waitlist.Enqueue(
            new Learner { Id = 3, Name = "Kumar", Age = 23, Course = "Python", RegistrationTime = new DateTime(2026, 12, 1, 8, 0, 0) },
            (1, new DateTime(2026, 12, 1, 8, 0, 0))
        );

        while (waitlist.Count > 0)
        {
            Learner learner = waitlist.Dequeue();

            Console.WriteLine(learner.Name);
        }
    }
    public static void Task2()
    {
        List<int> registrations = new List<int> { 1, 1, 2, 5, 3, 2, 4, 3, 5, 4, 1, 2, 3, 4, 5 };
        HashSet<int> uniqueRegistrations = new HashSet<int>();
        int removedCount = 0;
        foreach (int registration in registrations)
        {
            if (!uniqueRegistrations.Add(registration))
            {
                removedCount++;
            }
        }
        Console.WriteLine($"Number of removed registrations: {removedCount}");

        List<string> courses = ["Java","SQL","Python","C#","JavaScript"];
        ImmutableList<string> prerequisite = courses.ToImmutableList();

        ImmutableList<string> updatedPrerequisite = prerequisite.Add("C++");

        Console.WriteLine("Count of Prerequisite Courses: " + prerequisite.Count);
        Console.WriteLine("Count of Updated Prerequisite Courses: " + updatedPrerequisite.Count);
    }

    public static void Task4()
    {
       
        List<Learner> roster = new()
        {
            new Learner{Id = 1,Name = "Madhesh",Age = 21,Course = "C#",RegistrationTime = DateTime.Now},
            new Learner{Id = 2,Name = "Arun",Age = 22, Course = "Java",RegistrationTime = DateTime.Now}
        };

        string json = JsonSerializer.Serialize(roster);

        File.WriteAllLines("roster.json", new[] { json });

        Console.WriteLine("Objects are serialized to roster.json file");

        json = File.ReadAllLines("roster.json")[0];

        List<Learner> learners = JsonSerializer.Deserialize<List<Learner>>(json);

        List<string> lines = new();

        lines.Add("Id,Name,Age,Course");

        foreach (var learner in learners)
        {
            lines.Add(
                $"{learner.Id},{learner.Name},{learner.Age},{learner.Course}"
            );
        }

        File.WriteAllLines("roster.csv", lines);

        Console.WriteLine("JSON converted to CSV successfully!");
    }
    
}