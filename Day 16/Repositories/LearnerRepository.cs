using Day_16___LearnerProgressEFCore10.Data;
using Day_16___LearnerProgressEFCore10.DTOs;
using Day_16___LearnerProgressEFCore10.Entities;
using Day_16___LearnerProgressEFCore10.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Day_16___LearnerProgressEFCore10.Repositories;

public sealed class LearnerRepository(AppDbContext dbContext) : ILearnerRepository
{
    public async Task<Learner> AddAsync(
        Learner learner,
        CancellationToken cancellationToken)
    {
        await dbContext.Learners.AddAsync(learner, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return learner;
    }

    public Task<Learner?> GetByIdAsync(
        int learnerId,
        CancellationToken cancellationToken)
    {
        return dbContext.Learners
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LearnerId == learnerId, cancellationToken);
    }

    public async Task<IReadOnlyList<Learner>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Learners
            .AsNoTracking()
            .OrderBy(l => l.LearnerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Learner>> SearchAsync(
        string term,
        CancellationToken cancellationToken)
    {
        var pattern = $"%{term}%";

        return await dbContext.Learners
            .AsNoTracking()
            .Where(l => EF.Functions.Like(l.Name, pattern)
                || EF.Functions.Like(l.Email, pattern))
            .OrderBy(l => l.LearnerId)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> EmailExistsAsync(
        string email,
        int? excludingLearnerId,
        CancellationToken cancellationToken)
    {
        return dbContext.Learners.AnyAsync(
            l => l.Email == email
                && (!excludingLearnerId.HasValue || l.LearnerId != excludingLearnerId.Value),
            cancellationToken);
    }

    public async Task<Learner?> UpdateAsync(
        int learnerId,
        string name,
        string email,
        CancellationToken cancellationToken)
    {
        var learner = await dbContext.Learners
            .FirstOrDefaultAsync(l => l.LearnerId == learnerId, cancellationToken);

        if (learner is null)
        {
            return null;
        }

        learner.Name = name;
        learner.Email = email;
        dbContext.Learners.Update(learner);
        await dbContext.SaveChangesAsync(cancellationToken);
        return learner;
    }

    public async Task<bool> DeleteAsync(
        int learnerId,
        CancellationToken cancellationToken)
    {
        var learner = await dbContext.Learners
            .FirstOrDefaultAsync(l => l.LearnerId == learnerId, cancellationToken);

        if (learner is null)
        {
            return false;
        }

        dbContext.Learners.Remove(learner);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Learner>> GetLearnersForLazyLoadingAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Learners
            .OrderBy(l => l.LearnerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Learner>> GetLearnersWithEnrollmentsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Learners
            .AsNoTracking()
            .Include(l => l.Enrollments)
            .OrderBy(l => l.LearnerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LearnerProgressProjection>> GetLearnerEnrollmentProjectionAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Learners
            .AsNoTracking()
            .OrderBy(l => l.LearnerId)
            .Select(l => new LearnerProgressProjection(
                l.LearnerId,
                l.Name,
                l.Enrollments
                    .OrderBy(e => e.EnrollmentId)
                    .Select(e => new EnrollmentProjection(
                        e.EnrollmentId,
                        e.CourseId,
                        e.EnrolledOn))
                    .ToList()))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetLearnerEnrollmentCountsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Learners
            .AsNoTracking()
            .OrderBy(l => l.LearnerId)
            .Select(l => new LearnerEnrollmentCountDto(
                l.LearnerId,
                l.Name,
                l.Email,
                l.Enrollments.Count()))
            .ToListAsync(cancellationToken);
    }
}
