namespace Day_16___LearnerProgressEFCore10.Data;

public static class SqlQueryLogger
{
    private static readonly AsyncLocal<int> SuppressionDepth = new();

    public static void Write(string message)
    {
        if (SuppressionDepth.Value == 0)
        {
            Console.WriteLine(message);
        }
    }

    public static IDisposable Suppress()
    {
        var previousDepth = SuppressionDepth.Value;
        SuppressionDepth.Value = previousDepth + 1;
        return new LoggingScope(previousDepth);
    }

    private sealed class LoggingScope(int previousDepth) : IDisposable
    {
        public void Dispose()
        {
            SuppressionDepth.Value = previousDepth;
        }
    }
}
