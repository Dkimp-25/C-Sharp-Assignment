namespace Day_16___LearnerProgressEFCore10.Entities;

public class Learner
{
    public int LearnerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public virtual ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}
