using Day_16___LearnerProgressEFCore10.DTOs;
using Day_16___LearnerProgressEFCore10.Entities;
using Day_16___LearnerProgressEFCore10.Repositories;

namespace Day_16___LearnerProgressEFCore10.Interfaces;

public interface ILearnerRepository
{
    Task<Learner> AddAsync(Learner learner, CancellationToken cancellationToken);

    Task<Learner?> GetByIdAsync(int learnerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Learner>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Learner>> SearchAsync(string term, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(
        string email,
        int? excludingLearnerId,
        CancellationToken cancellationToken);

    Task<Learner?> UpdateAsync(
        int learnerId,
        string name,
        string email,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int learnerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Learner>> GetLearnersForLazyLoadingAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Learner>> GetLearnersWithEnrollmentsAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerProgressProjection>> GetLearnerEnrollmentProjectionAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetLearnerEnrollmentCountsAsync(
        CancellationToken cancellationToken);
}
