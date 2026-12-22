# ADO.NET vs EF Core comparison

## Query

Both implementations return `LearnerId`, `Name`, `Email`, and `EnrollmentCount`, including learners with no enrollments.

ADO.NET uses this aggregate query:

```sql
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
```

EF Core uses a no-tracking projection over the learner navigation:

```csharp
dbContext.Learners
    .AsNoTracking()
    .OrderBy(learner => learner.LearnerId)
    .Select(learner => new LearnerEnrollmentCountDto(
        learner.LearnerId,
        learner.Name,
        learner.Email,
        learner.Enrollments.Count()))
    .ToListAsync(cancellationToken);
```

For the tested model, EF Core generated this count query:

```sql
SELECT [l].[LearnerId], [l].[Name], [l].[Email], (
    SELECT COUNT(*)
    FROM [Enrollments] AS [e]
    WHERE [l].[LearnerId] = [e].[LearnerId])
FROM [Learners] AS [l]
ORDER BY [l].[LearnerId];
```

The generated SQL is logged to the application console when the corresponding menu option runs. Sensitive values are logged only in the Development environment. Benchmark SQL logging is temporarily suppressed so console I/O does not skew the measured query times. ADO.NET's query is a fixed statement with no input values, so it has no parameters to bind.

## Performance measurement

Choose option 11 from the console menu to compare the implementations. It warms up each implementation twice, then alternates ten measured runs per implementation. The warm-up runs are excluded from the averages. It compares the ordered results and fails explicitly if the implementations return different data.

**Measured results (one local run, 2026-12-10):**

| Implementation | Average query time |
|---|---:|
| ADO.NET | 3.138 ms |
| EF Core | 4.734 ms |

This run used local SQL Server LocalDB, two learners, and three enrollments. Both returned identical ordered results. Each implementation had two warm-up runs followed by ten measured runs. This small, local sample is illustrative only; it is not a general performance conclusion.

Memory allocation was not measured. Measuring allocations accurately for these asynchronous database calls requires a dedicated benchmark harness and controlled runtime/database conditions.

## Trade-offs

| Aspect | ADO.NET | EF Core |
|---|---|---|
| SQL | Explicit and fully controlled | Generated from LINQ; inspectable in console logging |
| Database round trips | One query execution | One query execution |
| Execution time | Measure on the target environment | Measure on the target environment |
| Memory | Not measured here | Not measured here |
| Code complexity | More command, reader, and mapping code | Shorter projection; model mapping is reused |
| Maintainability | SQL and mappings are maintained manually | LINQ and entity mappings keep application code cohesive |
| Developer productivity | Useful for precise SQL control | Faster for routine queries and changes to the model |

`AsNoTracking()` is used for read-only EF Core queries to avoid change-tracker setup and snapshots that are only useful when entities will be edited and saved.

For example, the read-only learner-list query produces SQL shaped like this:

```sql
SELECT [l].[LearnerId], [l].[Email], [l].[Name]
FROM [Learners] AS [l]
ORDER BY [l].[LearnerId];
```

## Lazy loading: N+1 demonstration

Choose option 6 to first load learners, then access `learner.Enrollments` for each one. With `N` learners, this produces one learner query plus one enrollment query for each learner: `1 + N` database queries. This is the N+1 problem.

Use the console SQL logs to observe the initial learner query followed by repeated enrollment queries. The next two menu options demonstrate the alternatives:

```sql
-- Lazy loading: one learner query, then one query for each learner
SELECT [l].[LearnerId], [l].[Email], [l].[Name]
FROM [Learners] AS [l]
ORDER BY [l].[LearnerId];

SELECT [e].[EnrollmentId], [e].[CourseId], [e].[EnrolledOn], [e].[LearnerId]
FROM [Enrollments] AS [e]
WHERE [e].[LearnerId] = @p;
```

- Option 7 uses `.Include(learner => learner.Enrollments)` to load the related rows in one query.
- Option 8 selects only the learner fields and enrollment details needed for display, also without tracking entities.

The eager query uses a `LEFT JOIN` from learners to enrollments:

```sql
SELECT [l].[LearnerId], [l].[Email], [l].[Name],
       [e].[EnrollmentId], [e].[CourseId], [e].[EnrolledOn], [e].[LearnerId]
FROM [Learners] AS [l]
LEFT JOIN [Enrollments] AS [e] ON [l].[LearnerId] = [e].[LearnerId]
ORDER BY [l].[LearnerId];
```

The projection uses a similar `LEFT JOIN` but selects only the learner ID/name and enrollment ID/course ID/date:

```sql
SELECT [l].[LearnerId], [l].[Name],
       [e].[EnrollmentId], [e].[CourseId], [e].[EnrolledOn]
FROM [Learners] AS [l]
LEFT JOIN [Enrollments] AS [e] ON [l].[LearnerId] = [e].[LearnerId]
ORDER BY [l].[LearnerId], [e].[EnrollmentId];
```

The projection is preferable when the full entity graph is not needed.

The projection avoids materializing complete entity objects when only display data is needed. Option 7 is useful when the application needs the related entity graph.

## Running the console application and observing SQL

Run the application with `dotnet run`. Choose options 6–8 to inspect lazy loading, eager loading, and projection SQL in the console output. Choose options 9–11 to inspect and compare the enrollment-count queries.
