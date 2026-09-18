namespace Faculty;

public static class SelfTests
{
    private static void Check(bool condition)
    {
        if (!condition) throw new Exception("Проверка не пройдена.");
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception($"Ожидалось исключение {typeof(T).Name}.");
    }

    private static (Teacher T, Student S, Course C) Ready()
    {
        var t = new Teacher("Преподаватель");
        var s = new Student("Студент");
        var c = new Course("Курс", t);
        c.OpenEnrollment(t);
        c.Enroll(s);
        c.Start(t);
        c.Complete(t);
        return (t, s, c);
    }

    public static int Run()
    {
        var tests = new List<(string Name, Action Body)>();
        tests.Add(("01 Начальное состояние", () =>
        {
            var c = new Course("Курс", new Teacher("Иванов"));
            Check(c.State == CourseState.Draft && c.StudentCount == 0);
        }));
        tests.Add(("02 Пустые имена запрещены", () =>
        {
            Throws<ArgumentException>(() => new Student(" "));
            Throws<ArgumentException>(() => new Teacher(""));
            Throws<ArgumentException>(() =>
                new Course("", new Teacher("Иванов")));
        }));
        tests.Add(("03 Запись до объявления запрещена", () =>
        {
            var c = new Course("Курс", new Teacher("Иванов"));
            Throws<InvalidOperationException>(() =>
                c.Enroll(new Student("Петров")));
            Check(c.StudentCount == 0);
        }));
        tests.Add(("04 Запись нескольких студентов", () =>
        {
            var t = new Teacher("Иванов");
            var c = new Course("Курс", t);
            c.OpenEnrollment(t);
            c.Enroll(new Student("Тёзка"));
            c.Enroll(new Student("Тёзка"));
            Check(c.StudentCount == 2);
        }));
        tests.Add(("05 Повторная запись запрещена", () =>
        {
            var t = new Teacher("Иванов");
            var c = new Course("Курс", t);
            var s = new Student("Петров");
            c.OpenEnrollment(t);
            c.Enroll(s);
            Throws<InvalidOperationException>(() => c.Enroll(s));
            Check(c.StudentCount == 1);
        }));
        tests.Add(("06 Чужой преподаватель", () =>
        {
            var x = Ready();
            var other = new Teacher(x.T.Name);
            var fresh = new Course("Курс", x.T);
            Throws<InvalidOperationException>(() =>
                fresh.OpenEnrollment(other));
            fresh.OpenEnrollment(x.T);
            fresh.Enroll(x.S);
            Throws<InvalidOperationException>(() => fresh.Start(other));
            fresh.Start(x.T);
            Throws<InvalidOperationException>(() => fresh.Complete(other));
            var a = new MemoryGradeArchive();
            Throws<InvalidOperationException>(() =>
                new GradingService(a).Assign(other, x.C, x.S, 5));
            Check(a.ReadAll().Count == 0);
        }));
        tests.Add(("07 Пустой курс не начинает обучение", () =>
        {
            var t = new Teacher("Иванов");
            var c = new Course("Курс", t);
            c.OpenEnrollment(t);
            Throws<InvalidOperationException>(() => c.Start(t));
            Check(c.State == CourseState.EnrollmentOpen);
        }));
        tests.Add(("08 Порядок этапов и закрытие записи", () =>
        {
            var t = new Teacher("Иванов");
            var c = new Course("Курс", t);
            Throws<InvalidOperationException>(() => c.Complete(t));
            c.OpenEnrollment(t);
            Throws<InvalidOperationException>(() => c.OpenEnrollment(t));
            c.Enroll(new Student("Петров"));
            c.Start(t);
            Check(c.State == CourseState.InProgress);
            Throws<InvalidOperationException>(() =>
                c.Enroll(new Student("Сидоров")));
            c.Complete(t);
            Check(c.State == CourseState.Completed);
            Throws<InvalidOperationException>(() => c.Start(t));
            Throws<InvalidOperationException>(() => c.Complete(t));
            Throws<InvalidOperationException>(() =>
                c.Enroll(new Student("Сидоров")));
        }));
        tests.Add(("09 Оценка только после обучения", () =>
        {
            var t = new Teacher("Иванов");
            var s = new Student("Петров");
            var c = new Course("Курс", t);
            var a = new MemoryGradeArchive();
            var service = new GradingService(a);
            c.OpenEnrollment(t);
            c.Enroll(s);
            Throws<InvalidOperationException>(() =>
                service.Assign(t, c, s, 5));
            c.Start(t);
            Throws<InvalidOperationException>(() =>
                service.Assign(t, c, s, 5));
            Check(a.ReadAll().Count == 0);
        }));
        tests.Add(("10 Оценка постороннему запрещена", () =>
        {
            var x = Ready();
            var a = new MemoryGradeArchive();
            Throws<InvalidOperationException>(() =>
                new GradingService(a).Assign(x.T, x.C,
                    new Student(x.S.Name), 5));
            Check(a.ReadAll().Count == 0);
        }));
        tests.Add(("11 Границы шкалы 2 и 5", () =>
        {
            foreach (int value in new[] { 2, 5 })
            {
                var x = Ready();
                var a = new MemoryGradeArchive();
                new GradingService(a).Assign(x.T, x.C, x.S, value);
                var g = a.ReadAll().Single();
                Check(g.Value == value && g.StudentId == x.S.Id
                    && g.CourseId == x.C.Id && g.StudentName == x.S.Name
                    && g.TeacherName == x.T.Name);
            }
        }));
        tests.Add(("12 Оценки вне диапазона", () =>
        {
            var x = Ready();
            var a = new MemoryGradeArchive();
            var service = new GradingService(a);
            foreach (int value in new[] { -1, 0, 1, 6, 100 })
                Throws<ArgumentOutOfRangeException>(() =>
                    service.Assign(x.T, x.C, x.S, value));
            Check(a.ReadAll().Count == 0);
        }));
        tests.Add(("13 Повторная оценка запрещена", () =>
        {
            var x = Ready();
            var a = new MemoryGradeArchive();
            var service = new GradingService(a);
            service.Assign(x.T, x.C, x.S, 4);
            Throws<InvalidOperationException>(() =>
                service.Assign(x.T, x.C, x.S, 5));
            Check(a.ReadAll().Single().Value == 4);
        }));
        tests.Add(("14 Несколько курсов и преподавателей", () =>
        {
            var x = Ready();
            var t2 = new Teacher("Другой преподаватель");
            var c2 = new Course("Другой курс", t2);
            c2.OpenEnrollment(t2);
            c2.Enroll(x.S);
            c2.Start(t2);
            c2.Complete(t2);
            var a = new MemoryGradeArchive();
            var service = new GradingService(a);
            service.Assign(x.T, x.C, x.S, 3);
            service.Assign(t2, c2, x.S, 5);
            Check(a.ReadAll().Count == 2);
        }));
        tests.Add(("15 Выдача копии архива", () =>
        {
            var x = Ready();
            var a = new MemoryGradeArchive();
            new GradingService(a).Assign(x.T, x.C, x.S, 5);
            var copy = (Grade[])a.ReadAll();
            copy[0] = copy[0] with { Value = 2 };
            Check(a.ReadAll().Single().Value == 5);
        }));
        tests.Add(("16 JSON сохраняется и запрещает дубликаты", () =>
        {
            string path = Path.GetFullPath($"test-{Guid.NewGuid()}.json");
            try
            {
                var x = Ready();
                var a = new JsonGradeArchive(path);
                Check(a.ReadAll().Count == 0);
                new GradingService(a).Assign(x.T, x.C, x.S, 5);
                var reopened = new JsonGradeArchive(path);
                Check(reopened.ReadAll().Single() == a.ReadAll().Single());
                Throws<InvalidOperationException>(() =>
                    new GradingService(reopened).Assign(x.T, x.C, x.S, 4));
                Check(reopened.ReadAll().Single().Value == 5);
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }));
        tests.Add(("17 Повреждённый JSON не затирается", () =>
        {
            string path = Path.GetFullPath($"test-{Guid.NewGuid()}.json");
            try
            {
                File.WriteAllText(path, "broken json");
                var x = Ready();
                Throws<System.Text.Json.JsonException>(() =>
                    new GradingService(new JsonGradeArchive(path))
                        .Assign(x.T, x.C, x.S, 5));
                Check(File.ReadAllText(path) == "broken json");
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }));

        int failed = 0;
        foreach (var test in tests)
        {
            try
            {
                test.Body();
                Console.WriteLine($"PASS {test.Name}");
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine($"FAIL {test.Name}: {ex.Message}");
            }
        }
        Console.WriteLine($"Всего: {tests.Count}; " +
            $"успешно: {tests.Count - failed}; ошибок: {failed}.");
        return failed == 0 ? 0 : 1;
    }
}
