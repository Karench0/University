#:property PublishAot=false
#:property Nullable=disable
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

class Program {
    public static void Main(string[] args) {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Encyclopedia book = CreateSample();
        if (args.Contains("--demo")) {
            book.Write(Console.Out);
            Console.WriteLine();
            book.SetStrategy(new HtmlFormat());
            book.Write(Console.Out);
            return;
        }

        Console.WriteLine("Энциклопедия «История в лицах»");
        Console.WriteLine("Команды: text, html, edit, add, exit");
        book.Write(Console.Out);
        string command;
        while ((command = Console.ReadLine()) != null) {
            try {
                switch (command.Trim().ToLowerInvariant()) {
                    case "text":
                        book.SetStrategy(new TextFormat());
                        book.Write(Console.Out);
                        break;
                    case "html":
                        book.SetStrategy(new HtmlFormat());
                        book.Write(Console.Out);
                        break;
                    case "edit":
                        Console.WriteLine("Введите название и год издания на отдельных строках.");
                        book.Read(Console.In);
                        break;
                    case "add":
                        Console.WriteLine("Тип записи: person, painter или writer.");
                        Person record = Input.ReadRequired(Console.In) switch {
                            "person" => new Person(),
                            "painter" => new Painter(),
                            "writer" => new Writer(),
                            _ => throw new ArgumentException("Неизвестный тип записи.")
                        };
                        Console.WriteLine("Введите имя, род деятельности и описание на отдельных строках.");
                        record.Read(Console.In);
                        book.Add(record);
                        break;
                    case "exit":
                        return;
                    default:
                        Console.WriteLine("Команды: text, html, edit, add, exit");
                        break;
                }
            } catch (ArgumentException ex) {
                Console.WriteLine(ex.Message);
            } catch (EndOfStreamException) {
                Console.WriteLine("Ввод прерван.");
                return;
            }
        }
    }

    public static Encyclopedia CreateSample() {
        return new Encyclopedia("История в лицах", 2026, new Person[] {
            new Person("Михаил Ломоносов", "Наука", "Работал в области химии и физики."),
            new Painter("Иван Айвазовский", "Маринист", "Писал морские пейзажи."),
            new Writer("Александр Пушкин", "Поэт и прозаик", "Автор романа «Евгений Онегин».")
        });
    }
}

static class Input {
    public static string ReadRequired(TextReader input) {
        string text = input.ReadLine() ?? throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустое значение.");
        return text.Trim();
    }
}

class Person {
    public string Name { get; private set; }
    public string Activity { get; private set; }
    public string Description { get; private set; }
    protected virtual string Category => "Личность";

    public Person() : this("Без имени", "Не указано", "Без описания") { }
    public Person(string name, string activity, string description) {
        Name = name;
        Activity = activity;
        Description = description;
    }
    public Person(Person other) : this(other.Name, other.Activity, other.Description) { }
    ~Person() { }

    public void Read(TextReader input) {
        string name = Input.ReadRequired(input);
        string activity = Input.ReadRequired(input);
        string description = Input.ReadRequired(input);
        Name = name;
        Activity = activity;
        Description = description;
    }
    public virtual Person Copy() { return new Person(this); }
    public virtual string Describe() {
        return $"{Category}: {Name} | {Activity} | {Description}";
    }
}

class Painter : Person {
    protected override string Category => "Живописец";
    public Painter() { }
    public Painter(string name, string activity, string description)
        : base(name, activity, description) { }
    public Painter(Painter other) : base(other) { }
    ~Painter() { }
    public override Person Copy() { return new Painter(this); }
}

class Writer : Person {
    protected override string Category => "Писатель";
    public Writer() { }
    public Writer(string name, string activity, string description)
        : base(name, activity, description) { }
    public Writer(Writer other) : base(other) { }
    ~Writer() { }
    public override Person Copy() { return new Writer(this); }
}

// STRATEGY: контекст выбирает формат вывода при выполнении программы.
class Encyclopedia {
    private Person[] records;
    private IRecordFormat strategy = new TextFormat();
    public string Title { get; private set; }
    public int Year { get; private set; }

    public Encyclopedia() : this("История в лицах", 2026, Array.Empty<Person>()) { }
    public Encyclopedia(string title, int year, Person[] records) {
        if (year < 1 || year > 9999) throw new ArgumentException("Недопустимый год издания.");
        Title = title;
        Year = year;
        this.records = records.Select(record => record.Copy()).ToArray();
    }
    public Encyclopedia(Encyclopedia other) : this(other.Title, other.Year, other.records) {
        strategy = other.strategy;
    }
    // Финализатор включён по заданию. У класса только управляемые поля.
    ~Encyclopedia() { }

    public void Read(TextReader input) {
        string title = Input.ReadRequired(input);
        if (!int.TryParse(Input.ReadRequired(input), out int year) || year < 1 || year > 9999)
            throw new ArgumentException("Недопустимый год издания.");
        Title = title;
        Year = year;
    }
    public void Add(Person record) {
        Person copy = record.Copy();
        Array.Resize(ref records, records.Length + 1);
        records[^1] = copy;
    }
    public void SetStrategy(IRecordFormat format) {
        strategy = format ?? throw new ArgumentNullException(nameof(format));
    }
    public void Write(TextWriter output) {
        string title = Title + ", " + Year.ToString(CultureInfo.InvariantCulture);
        output.WriteLine(strategy.FormatTitle(title));
        foreach (Person record in records) output.WriteLine(strategy.FormatRecord(record.Describe()));
    }
}

interface IRecordFormat {
    string FormatTitle(string title);
    string FormatRecord(string description);
}

class TextFormat : IRecordFormat {
    public string FormatTitle(string title) { return title; }
    public string FormatRecord(string description) { return description; }
}

class HtmlFormat : IRecordFormat {
    public string FormatTitle(string title) { return "<h1>" + Encode(title) + "</h1>"; }
    public string FormatRecord(string description) { return "<p>" + Encode(description) + "</p>"; }
    private static string Encode(string text) { return WebUtility.HtmlEncode(text); }
}
