using System.Text;
using Faculty;

Console.OutputEncoding = Encoding.UTF8;
if (args.Length == 1 && args[0] == "--test")
    return SelfTests.Run();
if (args.Length > 1 ||
    (args.Length == 1 && args[0] != "--memory"))
{
    Console.WriteLine("Запуск: Faculty [--test | --memory]");
    return 2;
}

try
{
    IGradeArchive archive = args.Contains("--memory")
        ? new MemoryGradeArchive()
        : new JsonGradeArchive("archive.json");
    var grading = new GradingService(archive);
    var teacher1 = new Teacher("Иванова Анна Сергеевна");
    var teacher2 = new Teacher("Петров Олег Игоревич");
    var karen = new Student("Мкртчян Карен Ашотович");
    var maria = new Student("Соколова Мария Андреевна");
    var course1 = new Course("Основы C#", teacher1);
    var course2 = new Course("Алгоритмы", teacher2);

    course1.OpenEnrollment(teacher1);
    course2.OpenEnrollment(teacher2);
    course1.Enroll(karen);
    course1.Enroll(maria);
    course2.Enroll(karen);
    Console.WriteLine("Запись: Основы C# — 2; Алгоритмы — 1.");

    course1.Start(teacher1);
    course2.Start(teacher2);
    Console.WriteLine("Студенты проходят обучение на двух курсах.");
    course1.Complete(teacher1);
    course2.Complete(teacher2);
    grading.Assign(teacher1, course1, karen, 5);
    grading.Assign(teacher1, course1, maria, 4);
    grading.Assign(teacher2, course2, karen, 5);
    Console.WriteLine("Курсы завершены. В архив добавлены 3 оценки.");
    foreach (var grade in archive.ReadAll())
        Console.WriteLine($"{grade.StudentName} | " +
            $"{grade.CourseTitle} | {grade.Value} | {grade.TeacherName}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
    return 1;
}
