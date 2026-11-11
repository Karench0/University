import java.io.*;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.security.MessageDigest;
import java.util.*;
import javax.xml.parsers.DocumentBuilderFactory;
import javax.xml.transform.*;
import javax.xml.transform.dom.DOMSource;
import javax.xml.transform.stream.StreamResult;
import org.w3c.dom.*;

public class Tests {
    public static void main(String[] args) {
        tests();
        summary();
    }

    private static void tests() {
        ArticleDirector director = new ArticleDirector(new XmlArticleBuilder());
        Article a = director.convert(sample(false));
        check(a.value("title").equals("Понятные паттерны"), "заголовок XML");
        check(a.value("authors").equals("Мкртчян"), "авторы XML");
        check(a.xml().contains("&lt;данных&gt;") && a.xml().contains("&amp;"), "экранирование XML");
        check(ArticleDirector.hash("abc").equals(
                "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD"), "известный SHA-256");
        badArgument(() -> director.convert(sample(true)), "неверный хеш");
        badArgument(() -> director.convert("короткий файл"), "структура статьи");
        badArgument(() -> director.convert("\na\nb\n" + ArticleDirector.hash("b")), "пустой заголовок");
        badArgument(() -> director.convert("a\nb\n\n" + ArticleDirector.hash("")), "пустой текст");
        check(director.convert(sample(false).replace("\n", "\r\n"))
                .value("text").equals(a.value("text")), "CRLF и LF");
        check(a.document.getDocumentElement().getChildNodes().getLength() == 4, "Reset сохраняет прежний продукт");
        String original = sample(false);
        int lastLine = original.lastIndexOf('\n') + 1;
        String lowerHash = original.substring(0, lastLine)
                + original.substring(lastLine).toLowerCase(Locale.ROOT);
        check(director.convert(lowerHash).value("title").equals("Понятные паттерны"),
                "хеш без учёта регистра");
        for (String film : Rental.FILMS) {
            Rental r = new Rental(film, "ru");
            check(r.audio() instanceof RussianAudio && r.subtitles() instanceof RussianSubtitles, "семья ru");
            r.setAudioLanguage("en");
            check(r.audio() instanceof EnglishAudio && r.subtitles() instanceof EnglishSubtitles, "семья en");
            r.setSubtitleLanguage("ru");
            check(r.audio().language().equals("ru"), "субтитры меняют аудио");
            r.selectFilm("Journey");
            check(r.audio().fileName().startsWith("Journey") && r.subtitles().fileName().startsWith("Journey"), "смена фильма");
            badArgument(() -> r.setAudioLanguage("de"), "неизвестный язык");
            check(r.audio().language().equals(r.subtitles().language()), "ошибка не разрушает комплект");
        }
        badArgument(() -> new Rental("Unknown", "ru"), "неизвестный фильм");
        for (int i = 0; i < 7; i++) check(new Tetromino(i).cells() == 4, "тетромино " + i);
        for (int i = 0; i < 2; i++) check(new SuperPiece(i).cells() > 4, "суперфигура " + i);
        PieceGenerator x = new PieceGenerator(18), y = new PieceGenerator(18);
        Set<String> names = new HashSet<>(); int supers = 0; boolean same = true;
        for (int i = 0; i < 200; i++) {
            Piece p = x.next(), q = y.next();
            same = same && p.toString().equals(q.toString()); names.add(p.name);
            if (p.cells() > 4) supers++;
        }
        check(same, "повторяемость 200 фигур");
        check(names.size() == 9, "весь конечный набор");
        check(supers > 0 && supers < 200, "оба типа фигур");
        check(new NormalCreator(new Random(1)).createPiece() instanceof Tetromino, "обычный фабричный метод");
        check(new SuperCreator(new Random(1)).createPiece() instanceof SuperPiece, "супер фабричный метод");
    }

    private static int checks;
    private static void check(boolean value, String name) {
        if (!value) throw new AssertionError(name);
        checks++;
        System.out.println("PASS: " + name);
    }
    private static void badArgument(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalArgumentException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонён аргумент: " + name);
    }
    private static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static String sample(boolean invalid) {
        String text = "Паттерны разделяют обязанности классов.\nJava & XML: сравнение <данных>.";
        String hash = invalid ? "0".repeat(64) : ArticleDirector.hash(text);
        return "Понятные паттерны\nМкртчян\n" + text + "\n" + hash;
    }
}
