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
            book.Decorate(2, person => new LifeYears(person, 1817, 1900));
            book.Decorate(2, person => new MajorWork(person, "Девятый вал"));
            book.Decorate(3, person => new MajorWork(person, "Евгений Онегин"));
            book.Write(Console.Out);
            Console.WriteLine();
            book.SetStrategy(new HtmlFormat());
            book.Write(Console.Out);
            return;
        }

        Console.WriteLine("Энциклопедия «История в лицах»");
        Console.WriteLine("Команды: text, html, edit, add, years, work, exit");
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
                    case "years":
                        Console.WriteLine("Введите номер записи, год рождения и год смерти.");
                        int number = Input.ReadNumber(Console.In);
                        int birth = Input.ReadNumber(Console.In);
                        int death = Input.ReadNumber(Console.In);
                        book.Decorate(number, person => new LifeYears(person, birth, death));
                        break;
                    case "work":
                        Console.WriteLine("Введите номер записи и название известного произведения.");
                        int index = Input.ReadNumber(Console.In);
                        string title = Input.ReadRequired(Console.In);
                        book.Decorate(index, person => new MajorWork(person, title));
                        break;
                    case "exit":
                        return;
                    default:
                        Console.WriteLine("Команды: text, html, edit, add, years, work, exit");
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
        return new Encyclopedia("История в лицах", 2026, new IPerson[] {
            new Person("Михаил Ломоносов", "Наука", "Работал в области химии и физики."),
            new Painter("Иван Айвазовский", "Маринист", "Писал морские пейзажи."),
            new Writer("Александр Пушкин", "Поэт и прозаик", "Автор романа «Евгений Онегин».")
        });
    }
}

static class Input {
    public static int ReadNumber(TextReader input) {
        if (!int.TryParse(ReadRequired(input), out int number))
            throw new ArgumentException("Ожидается целое число.");
        return number;
    }

    public static string ReadRequired(TextReader input) {
        string text = input.ReadLine() ?? throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустое значение.");
        return text.Trim();
    }
}

// COMPONENT: форматирование работает через один интерфейс для записей и обёрток.
interface IPerson {
    void Read(TextReader input);
    IPerson Copy();
    string Describe();
}

class Person : IPerson {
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
    public virtual IPerson Copy() { return new Person(this); }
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
    public override IPerson Copy() { return new Painter(this); }
}

class Writer : Person {
    protected override string Category => "Писатель";
    public Writer() { }
    public Writer(string name, string activity, string description)
        : base(name, activity, description) { }
    public Writer(Writer other) : base(other) { }
    ~Writer() { }
    public override IPerson Copy() { return new Writer(this); }
}

// STRATEGY: контекст выбирает формат вывода при выполнении программы.
class Encyclopedia {
    private IPerson[] records;
    private IRecordFormat strategy = new TextFormat();
    public string Title { get; private set; }
    public int Year { get; private set; }

    public Encyclopedia() : this("История в лицах", 2026, Array.Empty<IPerson>()) { }
    public Encyclopedia(string title, int year, IPerson[] records) {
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
    public void Add(IPerson record) {
        IPerson copy = record.Copy();
        Array.Resize(ref records, records.Length + 1);
        records[^1] = copy;
    }
    public void Decorate(int number, Func<IPerson, PersonDecorator> wrap) {
        if (number < 1 || number > records.Length)
            throw new ArgumentException("Номер записи вне диапазона.");
        records[number - 1] = wrap(records[number - 1]);
    }
    public void SetStrategy(IRecordFormat format) {
        strategy = format ?? throw new ArgumentNullException(nameof(format));
    }
    public void Write(TextWriter output) {
        string title = Title + ", " + Year.ToString(CultureInfo.InvariantCulture);
        output.WriteLine(strategy.FormatTitle(title));
        for (int i = 0; i < records.Length; i++) {
            string description = $"{i + 1}. {records[i].Describe()}";
            output.WriteLine(strategy.FormatRecord(description));
        }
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

// DECORATOR: обёртка делегирует обращение к записи и предоставляет тот же интерфейс.
abstract class PersonDecorator : IPerson {
    protected readonly IPerson inner;

    protected PersonDecorator(IPerson inner) {
        if (inner is not (Painter or Writer or PersonDecorator))
            throw new ArgumentException("Свойства доступны для живописцев и писателей.");
        this.inner = inner;
    }
    public void Read(TextReader input) { inner.Read(input); }
    public abstract IPerson Copy();
    public abstract string Describe();
}

class LifeYears : PersonDecorator {
    public int BirthYear { get; }
    public int DeathYear { get; }

    public LifeYears(IPerson inner, int birth, int death) : base(inner) {
        if (birth < 1 || death > 9999 || birth > death)
            throw new ArgumentException("Проверьте годы жизни.");
        BirthYear = birth;
        DeathYear = death;
    }
    public override IPerson Copy() { return new LifeYears(inner.Copy(), BirthYear, DeathYear); }
    public override string Describe() {
        return inner.Describe() + $" | Годы жизни: {BirthYear}–{DeathYear}";
    }
}

class MajorWork : PersonDecorator {
    public string WorkTitle { get; }

    public MajorWork(IPerson inner, string title) : base(inner) {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Укажите название произведения.");
        WorkTitle = title.Trim();
    }
    public override IPerson Copy() { return new MajorWork(inner.Copy(), WorkTitle); }
    public override string Describe() {
        return inner.Describe() + " | Известное произведение: " + WorkTitle;
    }
}
