
namespace Day_16___LearnerProgressEFCore10.Entities;

public class Enrollment
{
    public int EnrollmentId { get; set; }

    public int LearnerId { get; set; }

    public int CourseId { get; set; }

    public DateTime EnrolledOn { get; set; }

    public virtual Learner Learner { get; set; } = null!;

    public virtual Course Course { get; set; } = null!;
}
