using Day_16___LearnerProgressEFCore10.DTOs;

namespace Day_16___LearnerProgressEFCore10.Interfaces;

public interface ILearnerService
{
    Task<IReadOnlyList<LearnerResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<LearnerResponse?> GetByIdAsync(int learnerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerResponse>> SearchAsync(
        string term,
        CancellationToken cancellationToken);

    Task<LearnerResponse> CreateAsync(
        CreateLearnerInput input,
        CancellationToken cancellationToken);

    Task<LearnerResponse?> UpdateAsync(
        int learnerId,
        UpdateLearnerInput input,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int learnerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerWithEnrollmentsResponse>> GetWithEnrollmentsLazyAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerWithEnrollmentsResponse>> GetWithEnrollmentsEagerAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerWithEnrollmentsResponse>> GetWithEnrollmentsProjectionAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetEnrollmentCountsEfCoreAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetEnrollmentCountsAdoNetAsync(
        CancellationToken cancellationToken);

    Task<LearnerCountComparisonResponse> CompareEnrollmentCountQueriesAsync(
        CancellationToken cancellationToken);
}
