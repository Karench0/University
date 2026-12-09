#:property PublishAot=false
#:property Nullable=disable
#:property EnableDefaultCompileItems=true
#:property StartupObject=Tests
using System;
using System.IO;
using System.Linq;

public class Tests {
    private static int checks;

    public static void Main() {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Painter painter = new Painter("Иван Айвазовский", "Маринист", "Морские пейзажи.");
        IPerson years = new LifeYears(painter, 1817, 1900);
        IPerson decorated = new MajorWork(years, "Девятый вал");
        Check(years.Describe().Contains("Годы жизни: 1817–1900"), "декоратор годов жизни");
        Check(decorated.Describe() == years.Describe() + " | Известное произведение: Девятый вал",
              "цепочка декораторов сохраняет исходные поля и порядок");
        Check(!painter.Describe().Contains("Девятый вал") && !painter.Describe().Contains("1817"),
              "исходный компонент доступен без обёрток");
        IPerson writer = new MajorWork(new Writer("Пушкин", "Поэт", "Писал стихи."), "Полтава");
        Check(writer.Describe().StartsWith("Писатель: Пушкин") && writer.Describe().EndsWith("Полтава"),
              "декоратор произведения для писателя");
        IPerson copy = decorated.Copy();
        decorated.Read(new StringReader("Другое имя\nРеставратор\nРеставрировал картины."));
        Check(painter.Name == "Другое имя" && decorated.Describe().Contains("Девятый вал"),
              "ввод проходит к исходной записи через цепочку");
        Check(copy.Describe().Contains("Иван Айвазовский") && copy.Describe().Contains("1817–1900"),
              "копирование всей цепочки и исходной записи");

        Encyclopedia book = Program.CreateSample();
        string before = Render(book);
        book.Decorate(2, person => new MajorWork(person, "Картина <Эскиз> & этюд"));
        book.Decorate(2, person => new LifeYears(person, 1817, 1900));
        book.Decorate(3, person => new MajorWork(person, "Евгений Онегин"));
        string text = Render(book);
        Check(text.Contains("2. Живописец: Иван") && text.IndexOf("Картина", StringComparison.Ordinal)
              < text.IndexOf("1817", StringComparison.Ordinal), "обратный порядок обёрток в тексте");
        Check(text.Contains("3. Писатель: Александр") && text.Contains("произведение: Евгений Онегин"),
              "писатель декорируется через тот же метод");
        Check(before.Split('\n')[1] == text.Split('\n')[1], "обычная личность сохраняет исходное описание");
        book.SetStrategy(new HtmlFormat());
        string html = Render(book);
        Check(html.Split('\n').Count(s => s.StartsWith("<p>")) == 3 && html.Contains("1817–1900"),
              "стратегия HTML сохраняет все записи и дополнительные поля");
        Check(html.Contains("&lt;Эскиз&gt; &amp;"), "экранирование дополнительных свойств в HTML");
        book.SetStrategy(new TextFormat());
        Check(Render(book) == text, "обратная смена формата сохраняет цепочки");

        Expect(() => book.Decorate(1, p => new MajorWork(p, "Книга")), "ограничение на тип записи");
        Expect(() => book.Decorate(0, p => new MajorWork(p, "Книга")), "проверка номера записи");
        Expect(() => book.Decorate(2, p => new LifeYears(p, 1900, 1817)), "проверка порядка годов");
        Expect(() => book.Decorate(2, p => new MajorWork(p, " ")), "проверка названия произведения");
        Check(Render(book) == text, "ошибки сохраняют предыдущие записи");
        Check(Render(new Encyclopedia(book)) == text, "копирование энциклопедии с декораторами");
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static string Render(Encyclopedia book) {
        using StringWriter output = new StringWriter();
        book.Write(output);
        return output.ToString();
    }
    private static void Expect(Action action, string name) {
        try { action(); } catch (ArgumentException) { Check(true, name); return; }
        Check(false, name);
    }
    private static void Check(bool value, string name) {
        if (!value) throw new Exception(name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }
}
