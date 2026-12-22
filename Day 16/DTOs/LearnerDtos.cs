using System.ComponentModel.DataAnnotations;

namespace Day_16___LearnerProgressEFCore10.DTOs;

/// <summary>Input data used to create a learner.</summary>
public sealed record CreateLearnerInput
{
    /// <summary>The learner's name.</summary>
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    /// <summary>The learner's unique email address.</summary>
    [Required, EmailAddress, MaxLength(150)]
    public required string Email { get; init; }
}

/// <summary>Input data used to update a learner.</summary>
public sealed record UpdateLearnerInput
{
    /// <summary>The learner's updated name.</summary>
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    /// <summary>The learner's updated unique email address.</summary>
    [Required, EmailAddress, MaxLength(150)]
    public required string Email { get; init; }
}

/// <summary>Represents a learner.</summary>
public sealed record LearnerResponse(int LearnerId, string Name, string Email);

/// <summary>Represents an enrollment associated with a learner.</summary>
public sealed record EnrollmentResponse(
    int EnrollmentId,
    int CourseId,
    DateTimeOffset EnrolledOn);

/// <summary>Represents a learner and the enrollment details loaded for that learner.</summary>
public sealed record LearnerWithEnrollmentsResponse(
    int LearnerId,
    string Name,
    IReadOnlyList<EnrollmentResponse> Enrollments);

/// <summary>Reports timings and result parity for the two enrollment-count queries.</summary>
public sealed record LearnerCountComparisonResponse(
    int WarmupIterationsPerImplementation,
    int MeasurementIterationsPerImplementation,
    double AverageAdoNetMilliseconds,
    double AverageEfCoreMilliseconds,
    bool ResultsIdentical,
    IReadOnlyList<LearnerEnrollmentCountDto> Learners);
