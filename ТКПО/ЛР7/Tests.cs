#:property PublishAot=false
#:property Nullable=disable
#:property EnableDefaultCompileItems=true
#:property StartupObject=Tests
using System;
using System.IO;
using System.Linq;
using System.Net;

public class Tests {
    private static int checks;

    public static void Main() {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Encyclopedia book = Program.CreateSample();
        string text = Render(book);
        Check(CountLines(text) == 4, "заголовок и три записи отдельными строками");
        Check(text.Contains("Личность: Михаил") && text.Contains("Живописец: Иван")
              && text.Contains("Писатель: Александр"), "базовый класс и два наследника");
        book.SetStrategy(new HtmlFormat());
        string html = Render(book);
        Check(html.StartsWith("<h1>") && html.Split('\n').Count(s => s.StartsWith("<p>")) == 3,
              "формат HTML применяется ко всем записям");
        book.SetStrategy(new TextFormat());
        Check(Render(book) == text, "обратная смена стратегии на том же объекте");

        Person painter = new Painter();
        painter.Read(new StringReader("Иван\nПейзажист\nОписание <эскиз> & набросок"));
        book = new Encyclopedia("Том <1>", 2026, new Person[] { painter });
        Encyclopedia copy = new Encyclopedia(book);
        painter.Read(new StringReader("Другое имя\nДругая работа\nДругое описание"));
        book.Read(new StringReader("Том 2\n2025"));
        book.Add(new Writer());
        string copied = Render(copy);
        Check(copied.Contains("Том <1>, 2026") && copied.Contains("Живописец: Иван"),
              "конструктор копирования сохраняет заголовок и тип записи");
        Check(CountLines(copied) == 2 && !copied.Contains("Другое имя"),
              "копия энциклопедии независима");
        copy.SetStrategy(new HtmlFormat());
        string decoded = WebUtility.HtmlDecode(Render(copy));
        Check(Render(copy).Contains("&lt;1&gt;") && Render(copy).Contains("&amp;")
              && decoded.Contains("Описание <эскиз> & набросок"), "экранирование HTML");
        copy = new Encyclopedia(copy);
        Check(Render(copy).StartsWith("<h1>"), "копирование выбранного формата");
        Check(CountLines(Render(new Encyclopedia())) == 1, "пустая энциклопедия");

        string before = Render(book);
        Expect<ArgumentException>(() => book.Read(new StringReader("Новое название\n0")),
                                  "некорректный год отклонён");
        Check(Render(book) == before, "ошибочный ввод книги не меняет поля");
        before = painter.Describe();
        Expect<EndOfStreamException>(() => painter.Read(new StringReader("Иван\n")),
                                     "неполная запись отклонена");
        Check(painter.Describe() == before, "неполный ввод записи не меняет поля");
        Check(new Person(new Person()).Describe().Contains("Без имени"), "копия базовой записи");
        Check(new Writer(new Writer()).Describe().StartsWith("Писатель"), "копия записи писателя");
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static int CountLines(string text) {
        return text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
    }
    private static string Render(Encyclopedia book) {
        using StringWriter output = new StringWriter();
        book.Write(output);
        return output.ToString();
    }
    private static void Expect<T>(Action action, string name) where T : Exception {
        try { action(); } catch (T) { Check(true, name); return; }
        Check(false, name);
    }
    private static void Check(bool value, string name) {
        if (!value) throw new Exception(name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }
}
