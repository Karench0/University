namespace Faculty;

public sealed class GradingService
{
    private readonly IGradeArchive archive;
    public GradingService(IGradeArchive archive)
    {
        ArgumentNullException.ThrowIfNull(archive);
        this.archive = archive;
    }

    public void Assign(Teacher actor, Course course,
        Student student, int value)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(student);
        course.RequireTeacher(actor);
        if (course.State != CourseState.Completed)
            throw new InvalidOperationException("Курс ещё не завершён.");
        if (!course.HasStudent(student))
            throw new InvalidOperationException("Студент не записан.");
        if (value < 2 || value > 5)
            throw new ArgumentOutOfRangeException(nameof(value),
                "Оценка должна быть от 2 до 5.");
        archive.Save(new Grade(student.Id, student.Name,
            course.Id, course.Title, course.Teacher.Name, value));
    }
}
