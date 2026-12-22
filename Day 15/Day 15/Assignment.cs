using System;
using System.Collections.Generic;
using System.Text;

namespace Day_15
{
    class Assignment
    {
        delegate decimal Discount(decimal price = 100.00m);
        public static void Task1()
        {
            Func<decimal, decimal> discount10 = price => price * 0.90m;

            Func<decimal, decimal> discount20 = price => price * 0.80m;

            Func<decimal, decimal> flat100 = price => price - 100;

            List<Func<decimal, decimal>> discounts = new()
        {
            discount10,
            discount20,
            flat100
        };

            decimal originalPrice = 2000;

            decimal finalPrice = discounts.Aggregate(originalPrice, (currentPrice, discount) => discount(currentPrice));

            Console.WriteLine($"Original Price: {originalPrice}");
            Console.WriteLine($"Final Price: {finalPrice}");
        }
        public static void Task2()
        {
            // Task2 -> Using Lambda
            decimal originalPrice = 2000;
            Discount FinalPrice = price => ((price * 0.90m) * 0.80m) - 100.00m;
            Console.WriteLine($"Original Price: {originalPrice}");
            Console.WriteLine($"Final Price: {FinalPrice(originalPrice)}");
        }

        //Task-3
        public static void Task3()
        {
            List<Student> students = new()
        {
            new Student ( Name : "Arun", Score : 80 ),
            new Student ( Name : "Bala", Score : 45 ),
            new Student ( Name : "Anu", Score : 95 )
        };


            IEnumerable<Student> result = students
            .Where(s => s.Score > 70);

            // All records are loaded into application memory.
            // Where() filters the records in application memory.
            //only in memory records can be managed using IEnumerable Interface

            foreach (var student in result)
            {
                Console.WriteLine(student.Name);
            }

            //used On Database Querying using EF Core
            //EF Core can translate this LINQ query into SQL
            //Only matching records transferred to appilication memory on certain conditions appilied

            //pitfall of using .toList() Early
            //It transfers the entire dataset to the appiication memory and the perform the remaining chained functions
            //ToList() immediately executes the database query.
            // All student records are fetched from SQL Server.
            // All records are loaded into application memory.
            // Where() filters the records in application memory.
            //Stores the resulting elements in a new List<T> in memory.
        }
        public static void Task4()
        {
            List<Learner> learners = new()
        {
            new Learner { Name = "Arun", Class = "A", Fee = 1000, Discount = 100 },
            new Learner { Name = "Bala", Class = "B", Fee = 2000, Discount = 200 },
            new Learner { Name = "Anu", Class = "A", Fee = 1500, Discount = 150 },
            new Learner { Name = "Cathy", Class = "B", Fee = 2500, Discount = 250 },
            new Learner { Name = "David", Class = "C", Fee = 3000, Discount = 300 }
        };
            var result = learners
            .GroupBy(s => s.Class)
            .Select(g => new
            {
                ClassName = g.Key,
                TotalFee = g.Sum(s => s.Fee),
                AverageDiscount = g.Average(s => s.Discount),
                HighestDiscount = g.Max(s => s.Discount)
            });

            foreach (var item in result)
            {
                Console.WriteLine($"Class: {item.ClassName}");
                Console.WriteLine($"Total Fee: {item.TotalFee}");
                Console.WriteLine($"Average Discount: {item.AverageDiscount}");
                Console.WriteLine($"Highest Discount: {item.HighestDiscount}");
            }
        }
        public static void Task5()
        {
            List<Learner> learners = new()
        {
            new Learner { Name = "Arun", Class = "A", Fee = 1000, Discount = 100 },
            new Learner { Name = "Bala", Class = "B", Fee = 2000, Discount = 200 },
            new Learner { Name = "Anu", Class = "A", Fee = 1500, Discount = 150 },
            new Learner { Name = "Cathy", Class = "B", Fee = 2500, Discount = 250 },
            new Learner { Name = "David", Class = "C", Fee = 3000, Discount = 300 }
        };

            Func<decimal, decimal, decimal> calculateFee = (fee, discount) => fee - discount;

            var result = learners
                .Where(l => l.Fee > 1000)
                .Select(l => new
                {
                    l.Name,
                    l.Class,
                    OriginalFee = l.Fee,
                    Discount = l.Discount,
                    FinalFee = calculateFee(l.Fee, l.Discount)
                });

            foreach (var learner in result)
            {
                Console.WriteLine(
                    $"{learner.Name} | {learner.Class} | " +
                    $"Original: {learner.OriginalFee} | " +
                    $"Discount: {learner.Discount} | " +
                    $"Final: {learner.FinalFee}");
            }
        }
    }
}
