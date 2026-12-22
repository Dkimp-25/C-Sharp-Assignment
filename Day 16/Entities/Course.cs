namespace Day_16___LearnerProgressEFCore10.Entities;

public class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public virtual ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}
