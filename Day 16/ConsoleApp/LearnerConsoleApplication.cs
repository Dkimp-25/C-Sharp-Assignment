using Day_16___LearnerProgressEFCore10.DTOs;
using Day_16___LearnerProgressEFCore10.Exceptions;
using Day_16___LearnerProgressEFCore10.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Day_16___LearnerProgressEFCore10.ConsoleApp;

public sealed class LearnerConsoleApplication(
    IServiceScopeFactory scopeFactory,
    ILogger<LearnerConsoleApplication> logger)
{
    public async Task RunAsync()
    {
        Console.WriteLine("Learner Progress - EF Core 10 and ADO.NET");

        while (true)
        {
            PrintMenu();
            Console.Write("Select an option: ");
            var selection = Console.ReadLine();

            if (selection is null || selection.Trim() == "0")
            {
                return;
            }

            try
            {
                switch (selection.Trim())
                {
                    case "1":
                        await ListLearnersAsync();
                        break;
                    case "2":
                        await CreateLearnerAsync();
                        break;
                    case "3":
                        await UpdateLearnerAsync();
                        break;
                    case "4":
                        await DeleteLearnerAsync();
                        break;
                    case "5":
                        await SearchLearnersAsync();
                        break;
                    case "6":
                        await ShowEnrollmentsAsync("lazy");
                        break;
                    case "7":
                        await ShowEnrollmentsAsync("eager");
                        break;
                    case "8":
                        await ShowEnrollmentsAsync("projection");
                        break;
                    case "9":
                        await ShowEnrollmentCountsAsync(useAdoNet: false);
                        break;
                    case "10":
                        await ShowEnrollmentCountsAsync(useAdoNet: true);
                        break;
                    case "11":
                        await CompareQueriesAsync();
                        break;
                    case "12":
                        await GetLearnerByIdAsync();
                        break;
                    default:
                        Console.WriteLine("Choose a listed option.");
                        break;
                }
            }
            catch (LearnerEmailConflictException exception)
            {
                logger.LogWarning(exception, "A duplicate learner email was entered.");
                Console.WriteLine(exception.Message);
            }
            catch (ArgumentException exception)
            {
                logger.LogWarning(exception, "Invalid learner input.");
                Console.WriteLine($"Input error: {exception.Message}");
            }
            catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
            {
                logger.LogWarning(exception, "A unique learner constraint was violated.");
                Console.WriteLine("A learner with that email already exists.");
            }

            Console.WriteLine();
        }
    }

    private async Task ListLearnersAsync()
    {
        await WithLearnerServiceAsync(async service =>
        {
            var learners = await service.GetAllAsync(CancellationToken.None);
            PrintLearners(learners);
        });
    }

    private async Task CreateLearnerAsync()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? string.Empty;
        Console.Write("Email: ");
        var email = Console.ReadLine() ?? string.Empty;

        await WithLearnerServiceAsync(async service =>
        {
            var learner = await service.CreateAsync(
                new CreateLearnerInput { Name = name, Email = email },
                CancellationToken.None);
            Console.WriteLine($"Created learner #{learner.LearnerId}: {learner.Name} ({learner.Email})");
        });
    }

    private async Task GetLearnerByIdAsync()
    {
        var learnerId = ReadLearnerId();
        if (learnerId is null)
        {
            return;
        }

        await WithLearnerServiceAsync(async service =>
        {
            var learner = await service.GetByIdAsync(learnerId.Value, CancellationToken.None);
            Console.WriteLine(learner is null
                ? "Learner not found."
                : $"{learner.LearnerId}: {learner.Name} ({learner.Email})");
        });
    }

    private async Task UpdateLearnerAsync()
    {
        var learnerId = ReadLearnerId();
        if (learnerId is null)
        {
            return;
        }

        Console.Write("New name: ");
        var name = Console.ReadLine() ?? string.Empty;
        Console.Write("New email: ");
        var email = Console.ReadLine() ?? string.Empty;

        await WithLearnerServiceAsync(async service =>
        {
            var learner = await service.UpdateAsync(
                learnerId.Value,
                new UpdateLearnerInput { Name = name, Email = email },
                CancellationToken.None);
            Console.WriteLine(learner is null
                ? "Learner not found."
                : $"Updated learner #{learner.LearnerId}.");
        });
    }

    private async Task DeleteLearnerAsync()
    {
        var learnerId = ReadLearnerId();
        if (learnerId is null)
        {
            return;
        }

        await WithLearnerServiceAsync(async service =>
        {
            var deleted = await service.DeleteAsync(learnerId.Value, CancellationToken.None);
            Console.WriteLine(deleted ? "Learner deleted." : "Learner not found.");
        });
    }

    private async Task SearchLearnersAsync()
    {
        Console.Write("Name or email contains: ");
        var term = Console.ReadLine() ?? string.Empty;

        await WithLearnerServiceAsync(async service =>
        {
            var learners = await service.SearchAsync(term, CancellationToken.None);
            PrintLearners(learners);
        });
    }

    private async Task ShowEnrollmentsAsync(string loadingStrategy)
    {
        Console.WriteLine(loadingStrategy switch
        {
            "lazy" => "Lazy loading: watch the console SQL log for one query per learner.",
            "eager" => "Eager loading: learners and enrollments are loaded with Include.",
            _ => "Projection: only the required learner and enrollment fields are selected."
        });

        await WithLearnerServiceAsync(async service =>
        {
            var learners = loadingStrategy switch
            {
                "lazy" => await service.GetWithEnrollmentsLazyAsync(CancellationToken.None),
                "eager" => await service.GetWithEnrollmentsEagerAsync(CancellationToken.None),
                _ => await service.GetWithEnrollmentsProjectionAsync(CancellationToken.None)
            };

            if (learners.Count == 0)
            {
                Console.WriteLine("No learners found.");
                return;
            }

            foreach (var learner in learners)
            {
                Console.WriteLine($"{learner.LearnerId}: {learner.Name}");
                foreach (var enrollment in learner.Enrollments)
                {
                    Console.WriteLine(
                        $"  Enrollment #{enrollment.EnrollmentId}, course #{enrollment.CourseId}, " +
                        $"{enrollment.EnrolledOn:O}");
                }
            }
        });
    }

    private async Task ShowEnrollmentCountsAsync(bool useAdoNet)
    {
        await WithLearnerServiceAsync(async service =>
        {
            var learners = useAdoNet
                ? await service.GetEnrollmentCountsAdoNetAsync(CancellationToken.None)
                : await service.GetEnrollmentCountsEfCoreAsync(CancellationToken.None);

            Console.WriteLine(useAdoNet
                ? "Enrollment counts from ADO.NET:"
                : "Enrollment counts from EF Core:");
            PrintEnrollmentCounts(learners);
        });
    }

    private async Task CompareQueriesAsync()
    {
        await WithLearnerServiceAsync(async service =>
        {
            var comparison = await service.CompareEnrollmentCountQueriesAsync(
                CancellationToken.None);

            Console.WriteLine(
                $"Warm-up runs per implementation: {comparison.WarmupIterationsPerImplementation}");
            Console.WriteLine(
                $"Measured runs per implementation: {comparison.MeasurementIterationsPerImplementation}");
            Console.WriteLine(
                $"ADO.NET average: {comparison.AverageAdoNetMilliseconds:F3} ms");
            Console.WriteLine(
                $"EF Core average: {comparison.AverageEfCoreMilliseconds:F3} ms");
            Console.WriteLine($"Results identical: {comparison.ResultsIdentical}");
            Console.WriteLine($"Learners compared: {comparison.Learners.Count}");
            PrintEnrollmentCounts(comparison.Learners);
            Console.WriteLine(
                "Timings are environment-specific; memory allocations are not measured.");
        });
    }

    private async Task WithLearnerServiceAsync(Func<ILearnerService, Task> action)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<ILearnerService>();
        await action(service);
    }

    private static int? ReadLearnerId()
    {
        Console.Write("Learner ID: ");
        if (int.TryParse(Console.ReadLine(), out var learnerId) && learnerId > 0)
        {
            return learnerId;
        }

        Console.WriteLine("Enter a positive learner ID.");
        return null;
    }

    private static void PrintLearners(IEnumerable<LearnerResponse> learners)
    {
        var result = learners.ToList();
        if (result.Count == 0)
        {
            Console.WriteLine("No learners found.");
            return;
        }

        foreach (var learner in result)
        {
            Console.WriteLine($"{learner.LearnerId}: {learner.Name} ({learner.Email})");
        }
    }

    private static void PrintEnrollmentCounts(IEnumerable<LearnerEnrollmentCountDto> learners)
    {
        Console.WriteLine("LearnerId | Name | Email | EnrollmentCount");
        foreach (var learner in learners)
        {
            Console.WriteLine(
                $"{learner.LearnerId} | {learner.Name} | {learner.Email} | {learner.EnrollmentCount}");
        }
    }

    private static bool IsUniqueConstraintViolation(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException { Number: 2601 or 2627 })
            {
                return true;
            }
        }

        return false;
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1. List learners");
        Console.WriteLine("2. Add learner");
        Console.WriteLine("3. Update learner");
        Console.WriteLine("4. Delete learner");
        Console.WriteLine("5. Search learners by name or email");
        Console.WriteLine("6. Show enrollments (lazy loading / N+1)");
        Console.WriteLine("7. Show enrollments (eager loading / Include)");
        Console.WriteLine("8. Show enrollments (projection)");
        Console.WriteLine("9. Learner enrollment counts (EF Core)");
        Console.WriteLine("10. Learner enrollment counts (ADO.NET)");
        Console.WriteLine("11. Compare ADO.NET and EF Core performance");
        Console.WriteLine("12. Get learner by ID");
        Console.WriteLine("0. Exit");
    }
}
