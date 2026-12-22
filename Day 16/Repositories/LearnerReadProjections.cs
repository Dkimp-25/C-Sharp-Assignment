namespace Day_16___LearnerProgressEFCore10.Repositories;

public sealed record LearnerProgressProjection(
    int LearnerId,
    string Name,
    IReadOnlyList<EnrollmentProjection> Enrollments);

public sealed record EnrollmentProjection(
    int EnrollmentId,
    int CourseId,
    DateTime EnrolledOn);
