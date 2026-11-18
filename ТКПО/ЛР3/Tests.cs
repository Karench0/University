#:property PublishAot=false
#:property Nullable=disable
#:property EnableDefaultCompileItems=true
#:property StartupObject=Tests
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;

public class Tests {
    public static void Main(string[] args) {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        RunTests();
        Summary();
    }

    private static void RunTests() {
        ArticleDirector director = new ArticleDirector(new XmlArticleBuilder());
        Article a = director.Convert(Sample(false));
        Check(a.Value("title").Equals("Понятные паттерны"), "заголовок XML");
        Check(a.Value("authors").Equals("Мкртчян"), "авторы XML");
        Check(a.Xml().Contains("&lt;данных&gt;") && a.Xml().Contains("&amp;"), "экранирование XML");
        Check(ArticleDirector.Hash("abc").Equals(
                "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD"), "известный SHA-256");
        BadArgument(() => director.Convert(Sample(true)), "неверный хеш");
        BadArgument(() => director.Convert("короткий файл"), "структура статьи");
        BadArgument(() => director.Convert("\na\nb\n" + ArticleDirector.Hash("b")), "пустой заголовок");
        BadArgument(() => director.Convert("a\nb\n\n" + ArticleDirector.Hash("")), "пустой текст");
        Check(director.Convert(Sample(false).Replace("\n", "\r\n"))
                .Value("text").Equals(a.Value("text")), "CRLF и LF");
        Check(a.document.Root.Elements().Count() == 4, "Reset сохраняет прежний продукт");
        string original = Sample(false);
        int lastLine = original.LastIndexOf('\n') + 1;
        string lowerHash = original.Substring(0, lastLine)
                + original.Substring(lastLine).ToLowerInvariant();
        Check(director.Convert(lowerHash).Value("title").Equals("Понятные паттерны"),
                "хеш без учёта регистра");
        foreach (string film in Rental.FILMS) {
            Rental r = new Rental(film, "ru");
            Check(r.Audio() is RussianAudio && r.Subtitles() is RussianSubtitles, "семья ru");
            r.SetAudioLanguage("en");
            Check(r.Audio() is EnglishAudio && r.Subtitles() is EnglishSubtitles, "семья en");
            r.SetSubtitleLanguage("ru");
            Check(r.Audio().Language().Equals("ru"), "субтитры меняют аудио");
            r.SelectFilm("Journey");
            Check(r.Audio().FileName().StartsWith("Journey") && r.Subtitles().FileName().StartsWith("Journey"), "смена фильма");
            BadArgument(() => r.SetAudioLanguage("de"), "неизвестный язык");
            Check(r.Audio().Language().Equals(r.Subtitles().Language()), "ошибка не разрушает комплект");
        }
        BadArgument(() => new Rental("Unknown", "ru"), "неизвестный фильм");
        for (int i = 0; i < 7; i++) Check(new Tetromino(i).Cells() == 4, "тетромино " + i);
        for (int i = 0; i < 2; i++) Check(new SuperPiece(i).Cells() > 4, "суперфигура " + i);
        PieceGenerator x = new PieceGenerator(18), y = new PieceGenerator(18);
        HashSet<string> names = new HashSet<string>(); int supers = 0; bool same = true;
        for (int i = 0; i < 200; i++) {
            Piece p = x.Next(), q = y.Next();
            same = same && p.ToString().Equals(q.ToString()); names.Add(p.name);
            if (p.Cells() > 4) supers++;
        }
        Check(same, "повторяемость 200 фигур");
        Check(names.Count == 9, "весь конечный набор");
        Check(supers > 0 && supers < 200, "оба типа фигур");
        Check(new NormalCreator(new Random(1)).CreatePiece() is Tetromino, "обычный фабричный метод");
        Check(new SuperCreator(new Random(1)).CreatePiece() is SuperPiece, "супер фабричный метод");
    }

    private static int checks;
    private static void Check(bool value, string name) {
        if (!value) throw new Exception(name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }
    private static void BadArgument(Action action, string name) {
        try { action.Invoke(); }
        catch (ArgumentException) { Check(true, name); return; }
        throw new Exception("Не отклонён аргумент: " + name);
    }
    private static void Summary() {
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static string Sample(bool invalid) {
        string text = "Паттерны разделяют обязанности классов.\nC# & XML: сравнение <данных>.";
        string hash = invalid ? new string('0', 64) : ArticleDirector.Hash(text);
        return "Понятные паттерны\nМкртчян\n" + text + "\n" + hash;
    }
}
