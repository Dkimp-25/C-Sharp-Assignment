namespace Day_16___LearnerProgressEFCore10.DTOs;

/// <summary>Contains a learner and the number of their enrollments.</summary>
public sealed record LearnerEnrollmentCountDto(
    int LearnerId,
    string Name,
    string Email,
    int EnrollmentCount);
