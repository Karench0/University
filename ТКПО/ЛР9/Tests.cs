#:property PublishAot=false
#:property Nullable=disable
#:property EnableDefaultCompileItems=true
#:property StartupObject=Tests
using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using System.Linq;

public class Tests {
    private static int checks;

    public static void Main() {
        Console.OutputEncoding = Encoding.UTF8;
        TestTreeAndHandlers();
        TestSnapshot();
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static void TestTreeAndHandlers() {
        Encyclopedia book = new Encyclopedia("Том <1>", 2026);
        Painter painter = new Painter("Иван", "Маринист", "Эскиз <1> & этюд");
        Check(book.Add(painter) == "Живопись", "запрос обрабатывает первый обработчик");
        Check(book.Add(new Writer("Антон", "Писатель", "Пьеса")) == "Литература",
              "первый обработчик передаёт запрос второму");
        Check(book.Add(new Person("Михаил", "Наука", "Физика")) == "Наука и общество",
              "обычная личность доходит до третьего обработчика");
        painter.Read(new StringReader("Другое имя\nРеставратор\nОписание"));
        string text = Render(book);
        Check(text.Contains("      Живописец: Иван") && !text.Contains("Другое имя"),
              "дерево владеет копией добавленной личности");
        Check(text.Contains("  [Искусство]") && text.Contains("    [Живопись]")
              && text.Contains("    Личность: Михаил"), "текст показывает уровни дерева");
        Expect<ArgumentException>(() => book.Add(new UnknownPerson()), "запрос без обработчика");
        Expect<ArgumentNullException>(() => book.Add(null), "проверка пустого запроса");
        Check(Render(book) == text, "отклонённые запросы сохраняют дерево");

        book.SetStrategy(new HtmlFormat());
        string html = Render(book);
        XElement element = XElement.Parse("<article>" + html + "</article>");
        Check(element.Element("h1").Value == "Том <1>, 2026", "HTML-заголовок экранирован");
        XElement root = element.Element("section");
        XElement art = Section(root, "Искусство");
        Check(Section(art, "Живопись").Element("p").Value.Contains("Эскиз <1> & этюд"),
              "вложенная секция и экранированная запись живописца");
        Check(Section(art, "Литература").Element("p").Value.StartsWith("Писатель: Антон"),
              "запись писателя находится в своём подразделе");
        Check(Section(root, "Наука и общество").Element("p").Value.StartsWith("Личность: Михаил"),
              "обычная личность находится в отдельном разделе");
        Check(element.Descendants("p").Count() == 3, "все записи выводятся один раз");
    }

    private static void TestSnapshot() {
        Encyclopedia book = Program.CreateSample();
        book.SetStrategy(new HtmlFormat());
        string before = Render(book);
        Encyclopedia.Snapshot initial = book.Save();
        book.Read(new StringReader("Новый том\n2025"));
        book.Add(new Writer("Антон Чехов", "Драматург", "Вишнёвый сад"));
        book.SetStrategy(new TextFormat());
        string changed = Render(book);
        Encyclopedia.Snapshot edited = book.Save();
        Check(changed.StartsWith("Новый том, 2025") && changed.Contains("Антон Чехов"),
              "изменены метаданные, дерево и формат");
        book.Restore(initial);
        Check(Render(book) == before, "восстановлены метаданные, дерево и HTML-стратегия");
        book.Add(new Painter("Новый живописец", "Художник", "Описание"));
        book.Restore(initial);
        Check(Render(book) == before, "повторное восстановление использует исходный снимок");
        book.Restore(edited);
        Check(Render(book) == changed, "второй снимок сохраняет независимую версию");
        Expect<ArgumentException>(() => Program.CreateSample().Restore(initial),
                                  "снимок другой энциклопедии отклоняется");
        Expect<ArgumentNullException>(() => book.Restore(null), "пустой снимок отклоняется");
        Expect<ArgumentException>(() => book.Read(new StringReader("Неверный том\n0")),
                                  "неверный год отклоняется");
        Check(Render(book) == changed, "ошибки сохраняют последнее состояние");
    }

    private static XElement Section(XElement parent, string title) {
        return parent.Elements("section").Single(s => s.Elements().First().Value == title);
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
    private sealed class UnknownPerson : Person { }
}
