#:property PublishAot=false
#:property Nullable=disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

class Program {
    private const string Commands = "Команды: text, html, add, edit, save, restore, exit";

    public static void Main(string[] args) {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Encyclopedia book = CreateSample();
        if (args.Contains("--demo")) {
            Demo(book);
            return;
        }

        Encyclopedia.Snapshot saved = null;
        Console.WriteLine(Commands);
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
                    case "add":
                        ReadPerson(book);
                        break;
                    case "edit":
                        Console.WriteLine("Введите название и год издания на отдельных строках.");
                        book.Read(Console.In);
                        break;
                    case "save":
                        saved = book.Save();
                        Console.WriteLine("Снимок сохранён.");
                        break;
                    case "restore":
                        if (saved == null) {
                            Console.WriteLine("Сначала выполните save.");
                            break;
                        }
                        book.Restore(saved);
                        Console.WriteLine("Снимок восстановлен.");
                        book.Write(Console.Out);
                        break;
                    case "exit":
                        return;
                    default:
                        Console.WriteLine(Commands);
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

    private static void ReadPerson(Encyclopedia book) {
        Console.WriteLine("Тип записи: person, painter или writer.");
        Person record = Input.ReadRequired(Console.In).ToLowerInvariant() switch {
            "person" => new Person(),
            "painter" => new Painter(),
            "writer" => new Writer(),
            _ => throw new ArgumentException("Неизвестный тип записи.")
        };
        Console.WriteLine("Введите имя, род деятельности и описание на отдельных строках.");
        record.Read(Console.In);
        string section = book.Add(record);
        Console.WriteLine("Запись добавлена в раздел «" + section + "».");
    }

    public static Encyclopedia CreateSample() {
        Encyclopedia book = new Encyclopedia("История в лицах", 2026);
        book.Add(new Person("Михаил Ломоносов", "Наука", "Работал в области химии и физики."));
        book.Add(new Painter("Иван Айвазовский", "Маринист", "Писал морские пейзажи."));
        book.Add(new Writer("Александр Пушкин", "Поэт и прозаик", "Автор «Евгения Онегина»."));
        return book;
    }

    private static void Demo(Encyclopedia book) {
        Console.WriteLine("Исходное дерево");
        book.Write(Console.Out);
        Encyclopedia.Snapshot saved = book.Save();
        Console.WriteLine("Снимок сохранён.");
        string section = book.Add(new Writer("Антон Чехов", "Драматург", "Автор пьесы «Вишнёвый сад»."));
        Console.WriteLine("Добавлена запись в раздел «" + section + "».");
        book.SetStrategy(new HtmlFormat());
        book.Write(Console.Out);
        book.Restore(saved);
        Console.WriteLine("Снимок восстановлен.");
        book.Write(Console.Out);
    }
}

static class Input {
    public static string ReadRequired(TextReader input) {
        string text = input.ReadLine() ?? throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустое значение.");
        return text.Trim();
    }
}

// COMPOSITE: разделы и отдельные личности образуют одно дерево.
abstract class Entry {
    public abstract void Write(IRecordFormat format, TextWriter output, int depth);
    public abstract Entry Copy();
}

class Group : Entry {
    private readonly List<Entry> children = new List<Entry>();
    public string Name { get; }

    public Group(string name) { Name = name; }
    public Group(Group other) : this(other.Name) {
        children.AddRange(other.children.Select(child => child.Copy()));
    }
    public void Add(Entry entry) { children.Add(entry.Copy()); }
    public Group FindGroup(IEnumerable<string> path) {
        Group current = this;
        foreach (string part in path) {
            current = current.children.OfType<Group>().FirstOrDefault(group => group.Name == part)
                ?? throw new ArgumentException("Нет раздела «" + part + "».");
        }
        return current;
    }
    public override Group Copy() { return new Group(this); }
    public override void Write(IRecordFormat format, TextWriter output, int depth) {
        format.BeginGroup(output, Name, depth);
        foreach (Entry child in children) child.Write(format, output, depth + 1);
        format.EndGroup(output, depth);
    }
}

class Person : Entry {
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
    public void Read(TextReader input) {
        string name = Input.ReadRequired(input);
        string activity = Input.ReadRequired(input);
        string description = Input.ReadRequired(input);
        Name = name;
        Activity = activity;
        Description = description;
    }
    public override Person Copy() { return new Person(this); }
    public override void Write(IRecordFormat format, TextWriter output, int depth) {
        format.WriteRecord(output, $"{Category}: {Name} | {Activity} | {Description}", depth);
    }
}

class Painter : Person {
    protected override string Category => "Живописец";
    public Painter() { }
    public Painter(string name, string activity, string description)
        : base(name, activity, description) { }
    public Painter(Painter other) : base(other) { }
    public override Person Copy() { return new Painter(this); }
}

class Writer : Person {
    protected override string Category => "Писатель";
    public Writer() { }
    public Writer(string name, string activity, string description)
        : base(name, activity, description) { }
    public Writer(Writer other) : base(other) { }
    public override Person Copy() { return new Writer(this); }
}

// CHAIN OF RESPONSIBILITY: первый подходящий обработчик размещает запись.
abstract class PersonHandler {
    private readonly PersonHandler next;
    protected PersonHandler(PersonHandler next) { this.next = next; }
    protected abstract bool Accepts(Person person);
    protected abstract string[] SectionPath { get; }

    public string Handle(Group root, Person person) {
        if (Accepts(person)) {
            Group section = root.FindGroup(SectionPath);
            section.Add(person);
            return section.Name;
        }
        if (next != null) return next.Handle(root, person);
        throw new ArgumentException("Для этого типа записи нет обработчика.");
    }
}

class PainterHandler : PersonHandler {
    public PainterHandler(PersonHandler next) : base(next) { }
    protected override bool Accepts(Person person) { return person is Painter; }
    protected override string[] SectionPath => ["Искусство", "Живопись"];
}

class WriterHandler : PersonHandler {
    public WriterHandler(PersonHandler next) : base(next) { }
    protected override bool Accepts(Person person) { return person is Writer; }
    protected override string[] SectionPath => ["Искусство", "Литература"];
}

class GeneralHandler : PersonHandler {
    public GeneralHandler() : base(null) { }
    protected override bool Accepts(Person person) { return person.GetType() == typeof(Person); }
    protected override string[] SectionPath => ["Наука и общество"];
}

class Encyclopedia {
    private Group root;
    private IRecordFormat strategy = new TextFormat();
    private readonly PersonHandler handler = new PainterHandler(new WriterHandler(new GeneralHandler()));
    public string Title { get; private set; }
    public int Year { get; private set; }

    public Encyclopedia(string title, int year) {
        if (year < 1 || year > 9999) throw new ArgumentException("Недопустимый год издания.");
        Title = title;
        Year = year;
        root = new Group("Разделы");
        Group art = new Group("Искусство");
        art.Add(new Group("Живопись"));
        art.Add(new Group("Литература"));
        root.Add(art);
        root.Add(new Group("Наука и общество"));
    }
    public string Add(Person person) {
        return handler.Handle(root, person ?? throw new ArgumentNullException(nameof(person)));
    }
    public void Read(TextReader input) {
        string title = Input.ReadRequired(input);
        if (!int.TryParse(Input.ReadRequired(input), out int year) || year < 1 || year > 9999)
            throw new ArgumentException("Недопустимый год издания.");
        Title = title;
        Year = year;
    }
    public void SetStrategy(IRecordFormat format) {
        strategy = format ?? throw new ArgumentNullException(nameof(format));
    }
    public void Write(TextWriter output) {
        string title = Title + ", " + Year.ToString(CultureInfo.InvariantCulture);
        strategy.WriteTitle(output, title);
        root.Write(strategy, output, 0);
    }
    public Snapshot Save() { return new Snapshot(this); }
    public void Restore(Snapshot snapshot) {
        if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
        snapshot.ApplyTo(this);
    }

    // MEMENTO: снимок закрывает состояние от клиента и владеет копией дерева.
    public sealed class Snapshot {
        private readonly Encyclopedia owner;
        private readonly string title;
        private readonly int year;
        private readonly Group root;
        private readonly IRecordFormat strategy;

        internal Snapshot(Encyclopedia source) {
            owner = source;
            title = source.Title;
            year = source.Year;
            root = source.root.Copy();
            strategy = source.strategy;
        }
        internal void ApplyTo(Encyclopedia target) {
            if (!ReferenceEquals(owner, target))
                throw new ArgumentException("Снимок принадлежит другой энциклопедии.");
            Group restored = root.Copy();
            target.Title = title;
            target.Year = year;
            target.root = restored;
            target.strategy = strategy;
        }
    }
}

// STRATEGY: формат задаёт представление каждого уровня дерева.
interface IRecordFormat {
    void WriteTitle(TextWriter output, string title);
    void BeginGroup(TextWriter output, string name, int depth);
    void EndGroup(TextWriter output, int depth);
    void WriteRecord(TextWriter output, string description, int depth);
}

class TextFormat : IRecordFormat {
    public void WriteTitle(TextWriter output, string title) { output.WriteLine(title); }
    public void BeginGroup(TextWriter output, string name, int depth) {
        output.WriteLine(new string(' ', depth * 2) + "[" + name + "]");
    }
    public void EndGroup(TextWriter output, int depth) { }
    public void WriteRecord(TextWriter output, string description, int depth) {
        output.WriteLine(new string(' ', depth * 2) + description);
    }
}

class HtmlFormat : IRecordFormat {
    public void WriteTitle(TextWriter output, string title) {
        output.WriteLine("<h1>" + Encode(title) + "</h1>");
    }
    public void BeginGroup(TextWriter output, string name, int depth) {
        string indent = new string(' ', depth * 2);
        int level = Math.Min(6, depth + 2);
        output.WriteLine(indent + "<section>");
        output.WriteLine(indent + $"  <h{level}>" + Encode(name) + $"</h{level}>");
    }
    public void EndGroup(TextWriter output, int depth) {
        output.WriteLine(new string(' ', depth * 2) + "</section>");
    }
    public void WriteRecord(TextWriter output, string description, int depth) {
        output.WriteLine(new string(' ', depth * 2) + "<p>" + Encode(description) + "</p>");
    }
    private static string Encode(string text) { return WebUtility.HtmlEncode(text); }
}
