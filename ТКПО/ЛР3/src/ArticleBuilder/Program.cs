using System.Text;
using ArticleBuilder;
Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--test")) return Checks.Check.Run(SelfTests.Run);
try
{
    var director = new ArticleDirector(new XmlArticleBuilder());
    if (args.Length == 2)
    {
        director.ConvertFile(args[0]).Save(args[1]);
        Console.WriteLine("Статья проверена. Создан " + args[1]);
    }
    else if (args.Length == 0)
    {
        string data = Path.Combine(AppContext.BaseDirectory, "data");
        director.ConvertFile(Path.Combine(data, "valid.txt")).Save("article.xml");
        Console.WriteLine("Корректная статья: создан article.xml");
        try { director.ConvertFile(Path.Combine(data, "invalid.txt")); }
        catch (FormatException ex) { Console.WriteLine("Ожидаемая ошибка: " + ex.Message); }
    }
    else throw new ArgumentException("Запуск: ArticleBuilder [вход.txt выход.xml] или --test");
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or FormatException)
{ Console.Error.WriteLine(ex.Message); return 1; }
