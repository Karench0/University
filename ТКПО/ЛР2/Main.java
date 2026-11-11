import java.time.LocalDate;
import java.util.*;

public class Main {
    public static void main(String[] args) {
        if (args.length > 0 && args[0].equals("--test")) {
            tests(); summary(); return;
        }
        CatalogService catalog = new CatalogService(new MemoryProductRepository());
        Toy toy = new Toy(1, "Конструктор", 2490, 6);
        Television tv = new Television(2, "Vision 55", 52990, 55, "4K UHD");
        Milk milk = new Milk(3, "Фермерское", 119.90, 3.2, LocalDate.of(2026, 11, 20));
        catalog.register(toy); catalog.register(tv); catalog.register(milk);
        for (String text : catalog.descriptions()) System.out.println(text);
        System.out.printf(Locale.ROOT, "Всего: %.2f руб.%n", catalog.totalPrice());
        System.out.println(toy.play()); System.out.println(tv.showImage());
        System.out.println("Молоко просрочено на 11.11.2026: "
                + milk.isExpired(LocalDate.of(2026, 11, 11)));
    }

    static void tests() {
        Product[] products = {
            new Toy(1, "Игрушка", 100, 0),
            new Television(2, "ТВ", 200, 40, "HD"),
            new Milk(3, "Молоко", 50, 3, LocalDate.of(2026, 11, 11))
        };
        CatalogService c = new CatalogService(new MemoryProductRepository());
        for (Product p : products) c.register(p);
        near(350, c.totalPrice(), "LSP: сумма всех наследников");
        check(c.descriptions().size() == 3, "полиморфные описания");
        check(((Playable) products[0]).play().contains("Игрушка"), "узкий интерфейс Playable");
        check(((Displayable) products[1]).showImage().contains("HD"), "Displayable");
        Expirable m = (Expirable) products[2];
        check(!m.isExpired(LocalDate.of(2026, 11, 11)), "срок в день окончания");
        check(m.isExpired(LocalDate.of(2026, 11, 12)), "срок истёк");
        ProductRepository substitute = new FixedRepository(products);
        near(350, new CatalogService(substitute).totalPrice(), "DIP: другая реализация репозитория");
        badState(() -> c.register(new Toy(1, "Дубликат", 1, 1)), "повторный ID");
        for (double value : new double[] {-1, Double.NaN, Double.POSITIVE_INFINITY}) {
            badArgument(() -> new Toy(5, "Товар", value, 1), "недопустимая цена");
        }
        badArgument(() -> new Toy(0, "Товар", 1, 1), "нулевой ID");
        badArgument(() -> new Toy(1, " ", 1, 1), "пустое название");
        badArgument(() -> new Toy(1, "Товар", 1, -1), "отрицательный возраст");
        badArgument(() -> new Toy(1, "Товар", 1, 19), "возраст выше 18");
        badArgument(() -> new Television(1, "ТВ", 0, 0, "HD"), "нулевая диагональ");
        badArgument(() -> new Television(1, "ТВ", 0, 10, ""), "пустое разрешение");
        badArgument(() -> new Milk(1, "Молоко", 0, 101, LocalDate.now()), "жирность выше 100");
        badArgument(() -> new Milk(1, "Молоко", 0, Double.NaN, LocalDate.now()), "NaN жирности");
        badArgument(() -> new Milk(1, "Молоко", 0, 3, null), "дата отсутствует");
        badArgument(() -> new CatalogService(null), "нет репозитория");
        MemoryProductRepository repository = new MemoryProductRepository();
        repository.add(products[0]); repository.all().clear();
        check(repository.all().size() == 1, "репозиторий выдаёт копию");
        near(0, new Toy(4, "Бесплатно", 0, 18).getPrice(), "нулевая цена допустима");
    }

    static int checks;
    static void check(boolean value, String name) {
        if (!value) throw new AssertionError(name);
        checks++;
        System.out.println("PASS: " + name);
    }
    static void near(double expected, double actual, String name) {
        check(Double.isFinite(actual) && Math.abs(expected - actual)
                <= 1e-8 * Math.max(1, Math.abs(expected)), name);
    }
    static void badArgument(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalArgumentException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонён аргумент: " + name);
    }
    static void badState(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalStateException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонена операция: " + name);
    }
    static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }
}

interface ProductInfo {
    double getPrice();
    String description();
}
interface Playable { String play(); }
interface Displayable { String showImage(); }
interface Expirable { boolean isExpired(LocalDate date); }

abstract class Product implements ProductInfo {
    private final int id;
    private final String name;
    private final double price;
    Product(int id, String name, double price) {
        if (id <= 0 || name == null || name.isBlank()
                || !Double.isFinite(price) || price < 0)
            throw new IllegalArgumentException("Неверные данные товара.");
        this.id = id; this.name = name; this.price = price;
    }
    int getId() { return id; }
    String getName() { return name; }
    public double getPrice() { return price; }
    public abstract String description();
}

class Toy extends Product implements Playable {
    private final int minimumAge;
    Toy(int id, String name, double price, int minimumAge) {
        super(id, name, price);
        if (minimumAge < 0 || minimumAge > 18)
            throw new IllegalArgumentException("Возраст: 0..18.");
        this.minimumAge = minimumAge;
    }
    public String description() {
        return "Игрушка " + getName() + ", от " + minimumAge + " лет, " + getPrice() + " руб.";
    }
    public String play() { return "Игрушка " + getName() + " готова к игре."; }
}

class Television extends Product implements Displayable {
    private final double diagonal;
    private final String resolution;
    Television(int id, String name, double price, double diagonal, String resolution) {
        super(id, name, price);
        if (!Double.isFinite(diagonal) || diagonal <= 0
                || resolution == null || resolution.isBlank())
            throw new IllegalArgumentException("Неверные параметры телевизора.");
        this.diagonal = diagonal; this.resolution = resolution;
    }
    public String description() {
        return "Телевизор " + getName() + ", " + diagonal + " дюймов, "
                + resolution + ", " + getPrice() + " руб.";
    }
    public String showImage() { return getName() + " показывает " + resolution; }
}

class Milk extends Product implements Expirable {
    private final double fat;
    private final LocalDate expiration;
    Milk(int id, String name, double price, double fat, LocalDate expiration) {
        super(id, name, price);
        if (!Double.isFinite(fat) || fat < 0 || fat > 100 || expiration == null)
            throw new IllegalArgumentException("Неверные параметры молока.");
        this.fat = fat; this.expiration = expiration;
    }
    public String description() {
        return "Молоко " + getName() + ", " + fat + "%, до " + expiration
                + ", " + getPrice() + " руб.";
    }
    public boolean isExpired(LocalDate date) {
        if (date == null) throw new IllegalArgumentException("Нет даты проверки.");
        return date.isAfter(expiration);
    }
}

interface ProductRepository {
    void add(Product product);
    List<Product> all();
}

class MemoryProductRepository implements ProductRepository {
    private final List<Product> products = new ArrayList<>();
    public void add(Product product) {
        if (product == null) throw new IllegalArgumentException("Нет товара.");
        for (Product old : products) {
            if (old.getId() == product.getId()) throw new IllegalStateException("ID уже есть.");
        }
        products.add(product);
    }
    public List<Product> all() { return new ArrayList<>(products); }
}

class CatalogService {
    private final ProductRepository repository;
    CatalogService(ProductRepository repository) {
        if (repository == null) throw new IllegalArgumentException("Нет репозитория.");
        this.repository = repository;
    }
    void register(Product product) { repository.add(product); }
    double totalPrice() {
        double total = 0;
        for (ProductInfo p : repository.all()) total += p.getPrice();
        return total;
    }
    List<String> descriptions() {
        List<String> result = new ArrayList<>();
        for (ProductInfo p : repository.all()) result.add(p.description());
        return result;
    }
}

// Тестовая замена репозитория показывает зависимость сервиса от интерфейса.
class FixedRepository implements ProductRepository {
    private final List<Product> products;
    FixedRepository(Product[] source) { products = new ArrayList<>(Arrays.asList(source)); }
    public void add(Product product) { products.add(product); }
    public List<Product> all() { return new ArrayList<>(products); }
}
