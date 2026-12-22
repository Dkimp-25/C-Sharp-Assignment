using Day_16___LearnerProgressEFCore10.DTOs;
using Microsoft.Data.SqlClient;

namespace Day_16___LearnerProgressEFCore10.Repositories;

public sealed class AdoNetLearnerRepository(string connectionString)
{
    private const string EnrollmentCountSql = """
        SELECT
            l.LearnerId,
            l.Name,
            l.Email,
            COUNT(e.EnrollmentId) AS EnrollmentCount
        FROM dbo.Learners AS l
        LEFT JOIN dbo.Enrollments AS e
            ON l.LearnerId = e.LearnerId
        GROUP BY
            l.LearnerId,
            l.Name,
            l.Email
        ORDER BY
            l.LearnerId;
        """;

    public async Task<IReadOnlyList<LearnerEnrollmentCountDto>> GetLearnerEnrollmentCountsAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(EnrollmentCountSql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var learners = new List<LearnerEnrollmentCountDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            learners.Add(new LearnerEnrollmentCountDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }

        return learners;
    }
}
