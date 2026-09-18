using System.Text.Json;

namespace Faculty;

public interface IGradeArchive
{
    void Save(Grade grade);
    IReadOnlyList<Grade> ReadAll();
}

public sealed class MemoryGradeArchive : IGradeArchive
{
    private readonly List<Grade> grades = new();

    public void Save(Grade grade)
    {
        ArchiveRules.Check(grades, grade);
        grades.Add(grade);
    }

    public IReadOnlyList<Grade> ReadAll() => grades.ToArray();
}

public sealed class JsonGradeArchive : IGradeArchive
{
    private readonly string path;
    public JsonGradeArchive(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        this.path = Path.GetFullPath(path);
    }

    public IReadOnlyList<Grade> ReadAll()
    {
        if (!File.Exists(path)) return Array.Empty<Grade>();
        return JsonSerializer.Deserialize<List<Grade>>(
            File.ReadAllText(path))
            ?? throw new InvalidDataException("Некорректный архив.");
    }

    public void Save(Grade grade)
    {
        var grades = ReadAll().ToList();
        ArchiveRules.Check(grades, grade);
        grades.Add(grade);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".tmp";
        try
        {
            File.WriteAllText(temporary,
                JsonSerializer.Serialize(grades,
                    new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}

// Единые ограничения для обоих способов хранения.
internal static class ArchiveRules
{
    public static void Check(IEnumerable<Grade> grades, Grade grade)
    {
        ArgumentNullException.ThrowIfNull(grade);
        if (grade.Value < 2 || grade.Value > 5)
            throw new ArgumentOutOfRangeException(nameof(grade));
        if (grades.Any(g => g.StudentId == grade.StudentId
            && g.CourseId == grade.CourseId))
            throw new InvalidOperationException("Оценка уже выставлена.");
    }
}
