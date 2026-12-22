namespace Day_16___LearnerProgressEFCore10.Exceptions;

public sealed class LearnerEmailConflictException(string email)
    : Exception($"A learner with email '{email}' already exists.");
