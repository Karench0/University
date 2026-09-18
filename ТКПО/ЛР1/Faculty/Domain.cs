namespace Faculty;

public sealed class Student
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public Student(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}

public sealed class Teacher
{
    public string Name { get; }
    public Teacher(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}

public enum CourseState
{
    Draft, EnrollmentOpen, InProgress, Completed
}

public sealed class Course
{
    private readonly HashSet<Student> students = new();
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public Teacher Teacher { get; }
    public CourseState State { get; private set; }
    public int StudentCount => students.Count;

    public Course(string title, Teacher teacher)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(teacher);
        Title = title;
        Teacher = teacher;
        State = CourseState.Draft;
    }

    public void RequireTeacher(Teacher actor)
    {
        if (!ReferenceEquals(Teacher, actor))
            throw new InvalidOperationException("Это чужой курс.");
    }

    private void ChangeState(Teacher actor,
        CourseState expected, CourseState next)
    {
        RequireTeacher(actor);
        if (State != expected)
            throw new InvalidOperationException("Неверный этап курса.");
        State = next;
    }

    public void OpenEnrollment(Teacher actor) =>
        ChangeState(actor, CourseState.Draft,
            CourseState.EnrollmentOpen);

    public void Enroll(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (State != CourseState.EnrollmentOpen)
            throw new InvalidOperationException("Запись закрыта.");
        if (!students.Add(student))
            throw new InvalidOperationException("Студент уже записан.");
    }

    public bool HasStudent(Student student) => students.Contains(student);

    public void Start(Teacher actor)
    {
        if (StudentCount == 0)
            throw new InvalidOperationException("Нет студентов.");
        ChangeState(actor, CourseState.EnrollmentOpen,
            CourseState.InProgress);
    }

    public void Complete(Teacher actor) =>
        ChangeState(actor, CourseState.InProgress,
            CourseState.Completed);
}

// Снимок данных не зависит от дальнейшей жизни объектов курса.
public sealed record Grade(Guid StudentId, string StudentName,
    Guid CourseId, string CourseTitle, string TeacherName, int Value);
