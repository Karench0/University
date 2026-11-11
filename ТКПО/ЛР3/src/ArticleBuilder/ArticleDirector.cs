using System.Security.Cryptography;
using System.Text;
namespace ArticleBuilder;
public class ArticleDirector
{
    private readonly IArticleBuilder builder;
    public ArticleDirector(IArticleBuilder builder) { this.builder = builder; }
    public static string CalculateHash(string text)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
    public Article ConvertFile(string input)
    {
        string[] lines = File.ReadAllLines(input, Encoding.UTF8);
        if (lines.Length < 4) throw new FormatException("Нужны заголовок, авторы, текст, хеш.");
        if (string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1]))
            throw new FormatException("Заголовок и авторы не должны быть пустыми.");
        // Хешируем только текст: UTF-8, разделитель LF, без последнего перевода строки.
        string text = string.Join("\n", lines, 2, lines.Length - 3);
        if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Текст статьи пуст.");
        string hash = CalculateHash(text);
        if (!string.Equals(hash, lines[^1], StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Хеш текста не совпадает. XML не создан.");
        // Создание результата начинается только после успешной проверки.
        builder.Reset();
        builder.BuildTitle(lines[0]);
        builder.BuildAuthors(lines[1]);
        builder.BuildText(text);
        builder.BuildHash(hash);
        return builder.GetResult();
    }
}
