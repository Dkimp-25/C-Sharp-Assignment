using System.Diagnostics;
using Day_16___LearnerProgressEFCore10.Data;
using Day_16___LearnerProgressEFCore10.DTOs;
using Day_16___LearnerProgressEFCore10.Entities;
using Day_16___LearnerProgressEFCore10.Exceptions;
using Day_16___LearnerProgressEFCore10.Interfaces;
using Day_16___LearnerProgressEFCore10.Repositories;

namespace Day_16___LearnerProgressEFCore10.Services;

public sealed class LearnerService(
    ILearnerRepository learnerRepository,
    AdoNetLearnerRepository adoNetLearnerRepository) : ILearnerService
{
    private const int WarmupIterations = 2;
    private const int MeasurementIterations = 10;

    public async Task<IReadOnlyList<LearnerResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var learners = await learnerRepository.GetAllAsync(cancellationToken);
        return learners.Select(ToResponse).ToList();
    }

    public async Task<LearnerResponse?> GetByIdAsync(
        int learnerId,
        CancellationToken cancellationToken)
    {
        var learner = await learnerRepository.GetByIdAsync(learnerId, cancellationToken);
        return learner is null ? null : ToResponse(learner);
    }

    public async Task<IReadOnlyList<LearnerResponse>> SearchAsync(
        string term,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            throw new ArgumentException("Search term cannot be empty.", nameof(term));
        }

        var learners = await learnerRepository.SearchAsync(term.Trim(), cancellationToken);
        return learners.Select(ToResponse).ToList();
    }

    public async Task<LearnerResponse> CreateAsync(
        CreateLearnerInput input,
        CancellationToken cancellationToken)
    {
        var name = NormalizeRequired(input.Name, nameof(input.Name), 100);
        var email = NormalizeEmail(input.Email);

        if (await learnerRepository.EmailExistsAsync(email, null, cancellationToken))
        {
            throw new LearnerEmailConflictException(email);
        }

        var learner = await learnerRepository.AddAsync(new Learner
        {
            Name = name,
            Email = email
        }, cancellationToken);

        return ToResponse(learner);
    }

    public async Task<LearnerResponse?> UpdateAsync(
        int learnerId,
        UpdateLearnerInput input,
        CancellationToken cancellationToken)
    {
        var name = NormalizeRequired(input.Name, nameof(input.Name), 100);
        var email = NormalizeEmail(input.Email);

        if (await learnerRepository.EmailExistsAsync(email, learnerId, cancellationToken))
        {
            throw new LearnerEmailConflictException(email);
        }

        var learner = await learnerRepository.UpdateAsync(
            learnerId,
            name,
            email,
            cancellationToken);

        return learner is null ? null : ToResponse(learner);
    }

    public Task<bool> DeleteAsync(int learnerId, CancellationToken cancellationToken)
    {
        return learnerRepository.DeleteAsync(learnerId, cancellationToken);
    }

    public async Task<IReadOnlyList<LearnerWithEnrollmentsResponse>> GetWithEnrollmentsLazyAsync(
        CancellationToken cancellationToken)
    {
        var learners = await learnerRepository.GetLearnersForLazyLoadingAsync(cancellationToken);
        var result = new List<LearnerWithEnrollmentsResponse>();

        foreach (var learner in learners)
        {
            // Accessing this navigation triggers a lazy-load query for this learner.
            var enrollments = learner.Enrollments
                .OrderBy(enrollment => enrollment.EnrollmentId)
                .Select(ToResponse)
                .ToList();
            result.Add(new LearnerWithEnrollmentsResponse(
                learner.LearnerId,
                learner.Name,
                enrollments));
        }

        return result;
    }

    public async Task<IReadOnlyList<LearnerWithEnrollmentsResponse>> GetWithEnrollmentsEagerAsync(
        CancellationToken cancellationToken)
    {
        var learners = await learnerRepository.GetLearnersWithEnrollmentsAsync(cancellationToken);

        return learners.Select(learner => new LearnerWithEnrollmentsResponse(
            learner.LearnerId,
            learner.Name,
            learner.Enrollments
                .OrderBy(enrollment => enrollment.EnrollmentId)
                .Select(ToResponse)
                .ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<LearnerWithEnrollmentsResponse>> GetWithEnrollmentsProjectionAsync(
        CancellationToken cancellationToken)
    {
        var learners = await learnerRepository.GetLearnerEnrollmentProjectionAsync(cancellationToken);

        return learners.Select(learner => new LearnerWithEnrollmentsResponse(
            learner.LearnerId,
            learner.Name,
            learner.Enrollments
                .Select(enrollment => new EnrollmentResponse(
                    enrollment.EnrollmentId,
                    enrollment.CourseId,
                    ToUtcOffset(enrollment.EnrolledOn)))
                .ToList()))
            .ToList();
    }

    public Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetEnrollmentCountsEfCoreAsync(
        CancellationToken cancellationToken)
    {
        return learnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken);
    }

    public Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetEnrollmentCountsAdoNetAsync(
        CancellationToken cancellationToken)
    {
        return adoNetLearnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken);
    }

    public async Task<LearnerCountComparisonResponse> CompareEnrollmentCountQueriesAsync(
        CancellationToken cancellationToken)
    {
        using var sqlLogSuppression = SqlQueryLogger.Suppress();

        for (var i = 0; i < WarmupIterations; i++)
        {
            await learnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken);
            await adoNetLearnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken);
        }

        var adoNetTimes = new double[MeasurementIterations];
        var efCoreTimes = new double[MeasurementIterations];
        IReadOnlyList<LearnerEnrollmentCountDto> adoNetResults = [];
        IReadOnlyList<LearnerEnrollmentCountDto> efCoreResults = [];

        for (var i = 0; i < MeasurementIterations; i++)
        {
            if (i % 2 == 0)
            {
                (adoNetResults, adoNetTimes[i]) = await MeasureAsync(
                    () => adoNetLearnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken));
                (efCoreResults, efCoreTimes[i]) = await MeasureAsync(
                    () => learnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken));
            }
            else
            {
                (efCoreResults, efCoreTimes[i]) = await MeasureAsync(
                    () => learnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken));
                (adoNetResults, adoNetTimes[i]) = await MeasureAsync(
                    () => adoNetLearnerRepository.GetLearnerEnrollmentCountsAsync(cancellationToken));
            }
        }

        var resultsIdentical = adoNetResults.SequenceEqual(efCoreResults);
        if (!resultsIdentical)
        {
            throw new InvalidOperationException(
                "ADO.NET and EF Core returned different learner enrollment counts.");
        }

        return new LearnerCountComparisonResponse(
            WarmupIterations,
            MeasurementIterations,
            adoNetTimes.Average(),
            efCoreTimes.Average(),
            resultsIdentical,
            adoNetResults);
    }

    private static async Task<(IReadOnlyList<LearnerEnrollmentCountDto> Result, double Milliseconds)>
        MeasureAsync(Func<Task<IReadOnlyList<LearnerEnrollmentCountDto>>> query)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = await query();
        stopwatch.Stop();
        return (result, stopwatch.Elapsed.TotalMilliseconds);
    }

    private static LearnerResponse ToResponse(Learner learner)
    {
        return new LearnerResponse(learner.LearnerId, learner.Name, learner.Email);
    }

    private static EnrollmentResponse ToResponse(Enrollment enrollment)
    {
        return new EnrollmentResponse(
            enrollment.EnrollmentId,
            enrollment.CourseId,
            ToUtcOffset(enrollment.EnrolledOn));
    }

    private static DateTimeOffset ToUtcOffset(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => new DateTimeOffset(value),
            DateTimeKind.Local => new DateTimeOffset(value).ToUniversalTime(),
            _ => new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc))
        };
    }

    private static string NormalizeRequired(string value, string parameterName, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ArgumentException("Value cannot be empty.", parameterName);
        }

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.",
                parameterName);
        }

        return normalized;
    }

    private static string NormalizeEmail(string email)
    {
        var normalized = NormalizeRequired(email, nameof(email), 150);
        if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(normalized))
        {
            throw new ArgumentException("Enter a valid email address.", nameof(email));
        }

        return normalized;
    }
}
