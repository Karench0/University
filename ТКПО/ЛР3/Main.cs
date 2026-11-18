#:property PublishAot=false
#:property Nullable=disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;

class Program {
    public static void Main(string[] args) {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length == 3 && args[0].Equals("--convert")) {
            Article article = new ArticleDirector(new XmlArticleBuilder())
                    .ConvertFile(args[1]);
            File.WriteAllText(args[2], article.Xml(), Encoding.UTF8);
            Console.WriteLine("Статья проверена, XML сохранён.");
            return;
        }
        if (args.Length == 1 && args[0].Equals("--interactive")) {
            CinemaInteractive(); return;
        }
        int seed = 18;
        if (args.Length == 2 && args[0].Equals("--seed")) seed = int.Parse(args[1]);
        Console.WriteLine("1. Builder: проверка статьи и XML");
        ArticleDirector director = new ArticleDirector(new XmlArticleBuilder());
        Console.WriteLine(director.Convert(Sample(false)).Xml());
        try { director.Convert(Sample(true)); }
        catch (ArgumentException ex) { Console.WriteLine("Ожидаемая ошибка: " + ex.Message); }
        Console.WriteLine("2. Abstract Factory: кинопрокат");
        Rental rental = new Rental("Orbit", "ru");
        Console.WriteLine(rental);
        rental.SetAudioLanguage("en"); Console.WriteLine(rental);
        rental.SetSubtitleLanguage("ru"); Console.WriteLine(rental);
        rental.SelectFilm("Ocean"); Console.WriteLine(rental);
        Console.WriteLine("3. Factory Method: фигуры, seed=" + seed);
        PieceGenerator generator = new PieceGenerator(seed);
        for (int i = 0; i < 10; i++) Console.WriteLine(generator.Next());
        Console.WriteLine("Гарантированный показ суперфигуры:");
        Console.WriteLine(new SuperCreator(new Random(seed)).CreatePiece());
    }

    public static string Sample(bool invalid) {
        string text = "Паттерны разделяют обязанности классов.\nC# & XML: сравнение <данных>.";
        string hash = invalid ? new string('0', 64) : ArticleDirector.Hash(text);
        return "Понятные паттерны\nМкртчян\n" + text + "\n" + hash;
    }
    public static void CinemaInteractive() {
        Rental rental = new Rental("Orbit", "ru");
        Console.WriteLine("Фильмы: Orbit, Journey, Ocean.");
        Console.WriteLine("Команды: film имя, audio ru/en, sub ru/en, exit");
        string line;
        while ((line = Console.ReadLine()) != null) {
            line = line.Trim();
            if (line.Equals("exit")) return;
            string[] p = Regex.Split(line, @"\s+");
            try {
                if (p.Length != 2) throw new ArgumentException("Нужны команда и значение.");
                if (p[0].Equals("film")) rental.SelectFilm(p[1]);
                else if (p[0].Equals("audio")) rental.SetAudioLanguage(p[1]);
                else if (p[0].Equals("sub")) rental.SetSubtitleLanguage(p[1]);
                else throw new ArgumentException("Неизвестная команда.");
                Console.WriteLine(rental);
            } catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }
    }

}

class Article {
    public readonly System.Xml.Linq.XDocument document = new System.Xml.Linq.XDocument(new System.Xml.Linq.XElement("article"));
    public string Value(string name) { return document.Root.Element(name).Value; }
    public string Xml() { return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + document.ToString(); }
}

// BUILDER: отдельные шаги сборки статьи; директор зависит от этого интерфейса.
interface ArticleBuilder {
    void Reset(); void BuildTitle(string title); void BuildAuthors(string authors);
    void BuildText(string text); void BuildHash(string hash); Article GetResult();
}
class XmlArticleBuilder : ArticleBuilder {
    private Article article = new Article();
    public void Reset() { article = new Article(); }
    private void Add(string name, string value) { article.document.Root.Add(new System.Xml.Linq.XElement(name, value)); }
    public void BuildTitle(string title) { Add("title", title); }
    public void BuildAuthors(string authors) { Add("authors", authors); }
    public void BuildText(string text) { Add("text", text); }
    public void BuildHash(string hash) { Add("sha256", hash); }
    public Article GetResult() { return article; }
}
class ArticleDirector {
    private readonly ArticleBuilder builder;
    public ArticleDirector(ArticleBuilder builder) { this.builder = builder ?? throw new ArgumentException("Нет строителя."); }
    public static string Hash(string text) {
        return System.Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
    public Article ConvertFile(string path) { return Convert(File.ReadAllText(path, Encoding.UTF8)); }
    public Article Convert(string txt) {
        List<string> lines = new List<string>();
        using (StringReader reader = new StringReader(txt)) {
            string line;
            while ((line = reader.ReadLine()) != null) lines.Add(line);
        }
        if (lines.Count < 4) throw new ArgumentException("Нужно не менее четырёх строк.");
        string title = lines[0].TrimStart('\uFEFF'), authors = lines[1];
        string text = string.Join("\n", lines.Skip(2).Take(lines.Count - 3));
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(authors) || string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Пустая часть статьи.");
        // SHA-256 только тела статьи: UTF-8, LF между строками, без последнего LF.
        string calculated = Hash(text);
        if (!string.Equals(calculated, lines[^1], StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Хеш не совпадает. XML не создан.");
        builder.Reset(); builder.BuildTitle(title); builder.BuildAuthors(authors);
        builder.BuildText(text); builder.BuildHash(calculated);
        return builder.GetResult();
    }
}

interface AudioTrack { string Language(); string FileName(); }
interface Subtitles { string Language(); string FileName(); }
class RussianAudio : AudioTrack {
    private readonly string film;
    public RussianAudio(string film) { this.film = film; }
    public string Language() { return "ru"; }
    public string FileName() { return film + ".ru.audio"; }
}
class EnglishAudio : AudioTrack {
    private readonly string film;
    public EnglishAudio(string film) { this.film = film; }
    public string Language() { return "en"; }
    public string FileName() { return film + ".en.audio"; }
}
class RussianSubtitles : Subtitles {
    private readonly string film;
    public RussianSubtitles(string film) { this.film = film; }
    public string Language() { return "ru"; }
    public string FileName() { return film + ".ru.srt"; }
}
class EnglishSubtitles : Subtitles {
    private readonly string film;
    public EnglishSubtitles(string film) { this.film = film; }
    public string Language() { return "en"; }
    public string FileName() { return film + ".en.srt"; }
}
// ABSTRACT FACTORY: фабрика создаёт согласованную пару аудио и субтитров одного языка.
abstract class MediaFactory {
    public abstract AudioTrack CreateAudio(string film);
    public abstract Subtitles CreateSubtitles(string film);
}
class RussianFactory : MediaFactory {
    public override AudioTrack CreateAudio(string film) { return new RussianAudio(film); }
    public override Subtitles CreateSubtitles(string film) { return new RussianSubtitles(film); }
}
class EnglishFactory : MediaFactory {
    public override AudioTrack CreateAudio(string film) { return new EnglishAudio(film); }
    public override Subtitles CreateSubtitles(string film) { return new EnglishSubtitles(film); }
}
class Rental {
    public static readonly string[] FILMS = new string[] {"Orbit", "Journey", "Ocean" };
    private string film;
    private AudioTrack audio;
    private Subtitles subtitles;
    public Rental(string film, string language) {
        if (!FILMS.Contains(film)) throw new ArgumentException("Нет такого фильма.");
        this.film = film; SetLanguage(language);
    }
    public AudioTrack Audio() { return audio; }
    public Subtitles Subtitles() { return subtitles; }
    public void SelectFilm(string film) {
        if (!FILMS.Contains(film)) throw new ArgumentException("Нет такого фильма.");
        this.film = film; SetLanguage(audio.Language());
    }
    public void SetAudioLanguage(string language) { SetLanguage(language); }
    public void SetSubtitleLanguage(string language) { SetLanguage(language); }
    // Обе дорожки всегда создаются одной фабрикой.
    private void SetLanguage(string language) {
        MediaFactory factory;
        if ("ru".Equals(language)) factory = new RussianFactory();
        else if ("en".Equals(language)) factory = new EnglishFactory();
        else throw new ArgumentException("Язык: ru или en.");
        audio = factory.CreateAudio(film); subtitles = factory.CreateSubtitles(film);
    }
    public override string ToString() { return film + ": " + audio.FileName() + "; " + subtitles.FileName(); }
}

abstract class Piece {
    public readonly string name;
    private readonly string[] rows;
    public Piece(string name, string[] rows) { this.name = name; this.rows = (string[])rows.Clone(); }
    public int Cells() {
        int count = 0;
        foreach (string row in rows) foreach (char c in row.ToCharArray()) if (c == '#') count++;
        return count;
    }
    public override string ToString() {
        return name + ": " + Cells() + " клеток\n" + string.Join("\n", rows) + "\n";
    }
}
class Tetromino : Piece {
    private static readonly string[] NAMES = {"I", "O", "T", "S", "Z", "J", "L"};
    private static readonly string[][] ROWS = {
        new string[] {"####"}, new string[] {"##", "##"}, new string[] {"###", ".#."}, new string[] {".##", "##."},
        new string[] {"##.", ".##"}, new string[] {"#..", "###"}, new string[] {"..#", "###"}
    };
    public Tetromino(int index) : base(NAMES[index], ROWS[index]) { }
}
class SuperPiece : Piece {
    public SuperPiece(int index) : base(index == 0 ? "SuperCross" : "SuperLine",
                index == 0 ? new string[] {".#.", "###", ".#."} : new string[] {"######"}) {
    }
}
// FACTORY METHOD: наследник выбирает конкретный тип создаваемой фигуры.
abstract class PieceCreator {
    protected readonly Random random;
    public PieceCreator(Random random) { this.random = random; }
    public abstract Piece CreatePiece();
}
class NormalCreator : PieceCreator {
    public NormalCreator(Random random) : base(random) { }
    public override Piece CreatePiece() { return new Tetromino(random.Next(7)); }
}
class SuperCreator : PieceCreator {
    public SuperCreator(Random random) : base(random) { }
    public override Piece CreatePiece() { return new SuperPiece(random.Next(2)); }
}
class PieceGenerator {
    private readonly Random random;
    private readonly PieceCreator normal, superCreator;
    public PieceGenerator(int seed) {
        random = new Random(seed);
        normal = new NormalCreator(random); superCreator = new SuperCreator(random);
    }
    public Piece Next() {
        PieceCreator creator = random.Next(5) == 0 ? superCreator : normal;
        return creator.CreatePiece();
    }
}
