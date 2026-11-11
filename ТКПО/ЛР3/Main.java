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

public class Main {
    public static void main(String[] args) throws Exception {
        if (args.length == 3 && args[0].equals("--convert")) {
            Article article = new ArticleDirector(new XmlArticleBuilder())
                    .convertFile(Path.of(args[1]));
            Files.writeString(Path.of(args[2]), article.xml(), StandardCharsets.UTF_8);
            System.out.println("Статья проверена, XML сохранён.");
            return;
        }
        if (args.length == 1 && args[0].equals("--interactive")) {
            cinemaInteractive(); return;
        }
        int seed = 18;
        if (args.length == 2 && args[0].equals("--seed")) seed = Integer.parseInt(args[1]);
        System.out.println("1. Builder: проверка статьи и XML");
        ArticleDirector director = new ArticleDirector(new XmlArticleBuilder());
        System.out.println(director.convert(sample(false)).xml());
        try { director.convert(sample(true)); }
        catch (IllegalArgumentException ex) { System.out.println("Ожидаемая ошибка: " + ex.getMessage()); }
        System.out.println("2. Abstract Factory: кинопрокат");
        Rental rental = new Rental("Orbit", "ru");
        System.out.println(rental);
        rental.setAudioLanguage("en"); System.out.println(rental);
        rental.setSubtitleLanguage("ru"); System.out.println(rental);
        rental.selectFilm("Ocean"); System.out.println(rental);
        System.out.println("3. Factory Method: фигуры, seed=" + seed);
        PieceGenerator generator = new PieceGenerator(seed);
        for (int i = 0; i < 10; i++) System.out.println(generator.next());
        System.out.println("Гарантированный показ суперфигуры:");
        System.out.println(new SuperCreator(new Random(seed)).createPiece());
    }

    static String sample(boolean invalid) {
        String text = "Паттерны разделяют обязанности классов.\nJava & XML: сравнение <данных>.";
        String hash = invalid ? "0".repeat(64) : ArticleDirector.hash(text);
        return "Понятные паттерны\nМкртчян\n" + text + "\n" + hash;
    }
    static void cinemaInteractive() {
        Rental rental = new Rental("Orbit", "ru");
        System.out.println("Фильмы: Orbit, Journey, Ocean.");
        System.out.println("Команды: film имя, audio ru/en, sub ru/en, exit");
        Scanner input = new Scanner(System.in);
        while (input.hasNextLine()) {
            String line = input.nextLine().trim();
            if (line.equals("exit")) return;
            String[] p = line.split("\\s+");
            try {
                if (p.length != 2) throw new IllegalArgumentException("Нужны команда и значение.");
                if (p[0].equals("film")) rental.selectFilm(p[1]);
                else if (p[0].equals("audio")) rental.setAudioLanguage(p[1]);
                else if (p[0].equals("sub")) rental.setSubtitleLanguage(p[1]);
                else throw new IllegalArgumentException("Неизвестная команда.");
                System.out.println(rental);
            } catch (IllegalArgumentException ex) { System.out.println(ex.getMessage()); }
        }
    }

}

class Article {
    final Document document;
    Article() {
        try {
            document = DocumentBuilderFactory.newInstance().newDocumentBuilder().newDocument();
            document.appendChild(document.createElement("article"));
        } catch (Exception ex) { throw new IllegalStateException("Не удалось создать XML.", ex); }
    }
    String value(String name) {
        return document.getElementsByTagName(name).item(0).getTextContent();
    }
    String xml() {
        try {
            Transformer transformer = TransformerFactory.newInstance().newTransformer();
            transformer.setOutputProperty(OutputKeys.INDENT, "yes");
            transformer.setOutputProperty(OutputKeys.ENCODING, "UTF-8");
            StringWriter output = new StringWriter();
            transformer.transform(new DOMSource(document), new StreamResult(output));
            return output.toString();
        } catch (TransformerException ex) { throw new IllegalStateException("Ошибка XML.", ex); }
    }
}

interface ArticleBuilder {
    void reset();
    void buildTitle(String title);
    void buildAuthors(String authors);
    void buildText(String text);
    void buildHash(String hash);
    Article getResult();
}

class XmlArticleBuilder implements ArticleBuilder {
    private Article article = new Article();
    public void reset() { article = new Article(); }
    private void add(String name, String value) {
        Element element = article.document.createElement(name);
        element.setTextContent(value);
        article.document.getDocumentElement().appendChild(element);
    }
    public void buildTitle(String title) { add("title", title); }
    public void buildAuthors(String authors) { add("authors", authors); }
    public void buildText(String text) { add("text", text); }
    public void buildHash(String hash) { add("sha256", hash); }
    public Article getResult() { return article; }
}

class ArticleDirector {
    private final ArticleBuilder builder;
    ArticleDirector(ArticleBuilder builder) { this.builder = Objects.requireNonNull(builder); }
    static String hash(String text) {
        try {
            byte[] bytes = MessageDigest.getInstance("SHA-256")
                    .digest(text.getBytes(StandardCharsets.UTF_8));
            return HexFormat.of().withUpperCase().formatHex(bytes);
        } catch (java.security.NoSuchAlgorithmException ex) { throw new IllegalStateException(ex); }
    }
    Article convertFile(Path path) throws IOException {
        return convert(Files.readString(path, StandardCharsets.UTF_8));
    }
    Article convert(String txt) {
        List<String> lines = new ArrayList<>();
        try (BufferedReader reader = new BufferedReader(new StringReader(txt))) {
            String line;
            while ((line = reader.readLine()) != null) lines.add(line);
        } catch (IOException ex) { throw new UncheckedIOException(ex); }
        if (lines.size() < 4) throw new IllegalArgumentException("Нужно не менее четырёх строк.");
        String title = lines.get(0);
        if (title.startsWith("\uFEFF")) title = title.substring(1);
        String authors = lines.get(1);
        String text = String.join("\n", lines.subList(2, lines.size() - 1));
        if (title.isBlank() || authors.isBlank() || text.isBlank())
            throw new IllegalArgumentException("Пустая часть статьи.");
        // Хеш только текста: UTF-8, LF между строками, без последнего LF.
        String calculated = hash(text);
        if (!calculated.equalsIgnoreCase(lines.get(lines.size() - 1)))
            throw new IllegalArgumentException("Хеш не совпадает. XML не создан.");
        builder.reset(); builder.buildTitle(title); builder.buildAuthors(authors);
        builder.buildText(text); builder.buildHash(calculated);
        return builder.getResult();
    }
}

interface AudioTrack { String language(); String fileName(); }
interface Subtitles { String language(); String fileName(); }
class RussianAudio implements AudioTrack {
    private final String film;
    RussianAudio(String film) { this.film = film; }
    public String language() { return "ru"; }
    public String fileName() { return film + ".ru.audio"; }
}
class EnglishAudio implements AudioTrack {
    private final String film;
    EnglishAudio(String film) { this.film = film; }
    public String language() { return "en"; }
    public String fileName() { return film + ".en.audio"; }
}
class RussianSubtitles implements Subtitles {
    private final String film;
    RussianSubtitles(String film) { this.film = film; }
    public String language() { return "ru"; }
    public String fileName() { return film + ".ru.srt"; }
}
class EnglishSubtitles implements Subtitles {
    private final String film;
    EnglishSubtitles(String film) { this.film = film; }
    public String language() { return "en"; }
    public String fileName() { return film + ".en.srt"; }
}
abstract class MediaFactory {
    abstract AudioTrack createAudio(String film);
    abstract Subtitles createSubtitles(String film);
}
class RussianFactory extends MediaFactory {
    AudioTrack createAudio(String film) { return new RussianAudio(film); }
    Subtitles createSubtitles(String film) { return new RussianSubtitles(film); }
}
class EnglishFactory extends MediaFactory {
    AudioTrack createAudio(String film) { return new EnglishAudio(film); }
    Subtitles createSubtitles(String film) { return new EnglishSubtitles(film); }
}
class Rental {
    static final List<String> FILMS = List.of("Orbit", "Journey", "Ocean");
    private String film;
    private AudioTrack audio;
    private Subtitles subtitles;
    Rental(String film, String language) {
        if (!FILMS.contains(film)) throw new IllegalArgumentException("Нет такого фильма.");
        this.film = film; setLanguage(language);
    }
    AudioTrack audio() { return audio; }
    Subtitles subtitles() { return subtitles; }
    void selectFilm(String film) {
        if (!FILMS.contains(film)) throw new IllegalArgumentException("Нет такого фильма.");
        this.film = film; setLanguage(audio.language());
    }
    void setAudioLanguage(String language) { setLanguage(language); }
    void setSubtitleLanguage(String language) { setLanguage(language); }
    // Обе дорожки всегда создаются одной фабрикой.
    private void setLanguage(String language) {
        MediaFactory factory;
        if ("ru".equals(language)) factory = new RussianFactory();
        else if ("en".equals(language)) factory = new EnglishFactory();
        else throw new IllegalArgumentException("Язык: ru или en.");
        audio = factory.createAudio(film); subtitles = factory.createSubtitles(film);
    }
    public String toString() { return film + ": " + audio.fileName() + "; " + subtitles.fileName(); }
}

abstract class Piece {
    final String name;
    private final String[] rows;
    Piece(String name, String[] rows) { this.name = name; this.rows = rows.clone(); }
    int cells() {
        int count = 0;
        for (String row : rows) for (char c : row.toCharArray()) if (c == '#') count++;
        return count;
    }
    public String toString() {
        return name + ": " + cells() + " клеток\n" + String.join("\n", rows) + "\n";
    }
}
class Tetromino extends Piece {
    private static final String[] NAMES = {"I", "O", "T", "S", "Z", "J", "L"};
    private static final String[][] ROWS = {
        {"####"}, {"##", "##"}, {"###", ".#."}, {".##", "##."},
        {"##.", ".##"}, {"#..", "###"}, {"..#", "###"}
    };
    Tetromino(int index) { super(NAMES[index], ROWS[index]); }
}
class SuperPiece extends Piece {
    SuperPiece(int index) {
        super(index == 0 ? "SuperCross" : "SuperLine",
                index == 0 ? new String[] {".#.", "###", ".#."} : new String[] {"######"});
    }
}
abstract class PieceCreator {
    protected final Random random;
    PieceCreator(Random random) { this.random = random; }
    abstract Piece createPiece();
}
class NormalCreator extends PieceCreator {
    NormalCreator(Random random) { super(random); }
    Piece createPiece() { return new Tetromino(random.nextInt(7)); }
}
class SuperCreator extends PieceCreator {
    SuperCreator(Random random) { super(random); }
    Piece createPiece() { return new SuperPiece(random.nextInt(2)); }
}
class PieceGenerator {
    private final Random random;
    private final PieceCreator normal, superCreator;
    PieceGenerator(int seed) {
        random = new Random(seed);
        normal = new NormalCreator(random); superCreator = new SuperCreator(random);
    }
    Piece next() {
        PieceCreator creator = random.nextInt(5) == 0 ? superCreator : normal;
        return creator.createPiece();
    }
}
