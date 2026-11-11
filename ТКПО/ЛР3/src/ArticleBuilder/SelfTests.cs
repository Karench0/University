using System.Text;
using Checks;
namespace ArticleBuilder;
public static class SelfTests
{
    public static void Run()
    {
        var director = new ArticleDirector(new XmlArticleBuilder());
        string data = Path.Combine(AppContext.BaseDirectory, "data");
        Article article = director.ConvertFile(Path.Combine(data, "valid.txt"));
        Check.True(article.Document.Root!.Element("title")!.Value == "Понятные паттерны", "заголовок");
        Check.True(article.Document.Root.Element("text")!.Value.Contains("<данных>"), "XML экранирование");
        Check.Throws<FormatException>(() => director.ConvertFile(Path.Combine(data, "invalid.txt")), "неверный хеш");
        Check.True(ArticleDirector.CalculateHash("abc") ==
            "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", "известный SHA-256");
        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid()+".txt");
        try
        {
            File.WriteAllText(temp, "нет структуры", Encoding.UTF8);
            Check.Throws<FormatException>(() => director.ConvertFile(temp), "короткий файл");
            File.WriteAllText(temp, "\na\nb\n"+ArticleDirector.CalculateHash("b"));
            Check.Throws<FormatException>(() => director.ConvertFile(temp), "пустой заголовок");
            File.WriteAllText(temp, "a\nb\n\n"+ArticleDirector.CalculateHash(""));
            Check.Throws<FormatException>(() => director.ConvertFile(temp), "пустой текст");
            File.WriteAllText(temp, File.ReadAllText(Path.Combine(data,"valid.txt"))
                .Replace("\r\n", "\n").Replace("\n", "\r\n"));
            Check.True(director.ConvertFile(temp).Document.ToString() == article.Document.ToString(), "CRLF и LF");
            Check.True(article.Document.Root.Elements().Count() == 4, "Reset не меняет старый результат");
            string xml = temp+".xml";
            try
            {
                article.Save(xml);
                Check.True(System.Xml.Linq.XDocument.Load(xml).Root!.Element("authors")!.Value == "Мкртчян", "сохранение XML");
            }
            finally { File.Delete(xml); }
        }
        finally { File.Delete(temp); }
        Check.Throws<FileNotFoundException>(() => director.ConvertFile(temp), "файл отсутствует");
    }
}
