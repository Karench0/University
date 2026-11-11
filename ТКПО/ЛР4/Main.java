import java.math.BigDecimal;

public class Main {
    public static void main(String[] args) {
        if (args.length > 0 && args[0].equals("--test")) {
            tests(); summary(); return;
        }
        GasTarget gas = new GasAdapter(0.05, 0.32, 0.032);
        System.out.println(gas.Passport());
        System.out.println("Изменение давления 300 -> 330 К: " + gas.GetDp(300, 330) + " Па");
        gas.ModifVolume(0.05); System.out.println(gas.Passport());
        System.out.println("После удвоения объёма: " + gas.GetDp(300, 330) + " Па");
        TourFacade facade = new TourFacade();
        TourOptions options = new TourOptions(7, Country.TURKEY, 4, Meals.ALL_INCLUSIVE);
        for (TourKind kind : TourKind.values())
            System.out.println(kind + ": " + facade.calculate(kind, options) + " руб.");
        System.out.println("Все тарифы учебные.");
    }
    static void tests() {
        GasAdapter gas = new GasAdapter(0.05, 0.32, 0.032);
        near(10, gas.AmountOfMatter(), "количество вещества");
        near(498600, gas.GetPressure(300), "давление по СИ");
        near(49860, gas.GetDp(300, 330), "рост давления");
        near(-49860, gas.GetDp(330, 300), "снижение давления");
        near(0, gas.GetDp(300, 300), "температура не меняется");
        gas.ModifVolume(0.05); near(249300, gas.GetPressure(300), "удвоение объёма");
        badArgument(() -> gas.ModifVolume(-0.1), "нулевой итоговый объём");
        near(249300, gas.GetPressure(300), "ошибка не меняет объём");
        for (double value : new double[] {0, -1, Double.NaN, Double.POSITIVE_INFINITY}) {
            badArgument(() -> new GasCylinder(value, 1, 1), "неверный объём");
            badArgument(() -> new GasCylinder(1, value, 1), "неверная масса");
            badArgument(() -> new GasCylinder(1, 1, value), "неверная молярная масса");
        }
        badArgument(() -> gas.GetPressure(0), "абсолютный ноль");
        badArgument(() -> gas.GetDp(-1, 300), "отрицательная температура");
        badArgument(() -> gas.ModifVolume(Double.NaN), "NaN изменения объёма");
        TourFacade f = new TourFacade();
        TourOptions o = new TourOptions(7, Country.TURKEY, 4, Meals.ALL_INCLUSIVE);
        check(f.calculate(TourKind.BEACH, o).compareTo(new BigDecimal("54840")) == 0, "цена пляжа");
        check(f.calculate(TourKind.EXCURSION, o).compareTo(new BigDecimal("63240")) == 0, "цена экскурсии");
        check(f.calculate(TourKind.SKI, o).compareTo(new BigDecimal("71640")) == 0, "цена лыж");
        check(f.calculate(TourKind.BEACH, new TourOptions(1, Country.RUSSIA, 1, Meals.TWO))
                .compareTo(new BigDecimal("12000")) == 0, "минимальная путёвка");
        check(f.calculate(TourKind.SKI, new TourOptions(365, Country.AUSTRIA, 5, Meals.THREE))
                .compareTo(new BigDecimal("4162400")) == 0, "верхние границы");
        for (int days : new int[] {0, -1, 366})
            badArgument(() -> new TourOptions(days, Country.RUSSIA, 3, Meals.TWO), "длительность");
        for (int stars : new int[] {0, 6})
            badArgument(() -> new TourOptions(1, Country.RUSSIA, stars, Meals.TWO), "звёзды");
        badArgument(() -> new TourOptions(1, null, 3, Meals.TWO), "нет страны");
        badArgument(() -> new TourOptions(1, Country.RUSSIA, 3, null), "нет питания");
        badArgument(() -> f.calculate(null, o), "нет типа путёвки");
        badArgument(() -> f.calculate(TourKind.BEACH, null), "нет параметров");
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

class GasCylinder {
    protected double Volume, Mass, Molar;
    GasCylinder(double volume, double mass, double molar) {
        positive(volume); positive(mass); positive(molar);
        Volume = volume; Mass = mass; Molar = molar;
    }
    static void positive(double value) {
        if (!Double.isFinite(value) || value <= 0)
            throw new IllegalArgumentException("Нужно положительное конечное значение.");
    }
    double AmountOfMatter() { return Mass / Molar; }
    double GetPressure(int T) {
        positive(T);
        // Единицы СИ: м3, кг, кг/моль, К; результат в Па.
        double pressure = AmountOfMatter() * 8.31 * T / Volume;
        if (!Double.isFinite(pressure)) throw new ArithmeticException("Переполнение давления.");
        return pressure;
    }
    public String toString() {
        return "V=" + Volume + " м3; m=" + Mass + " кг; M=" + Molar + " кг/моль";
    }
}
interface GasTarget {
    void ModifVolume(double dV);
    double GetDp(int T0, int T1);
    String Passport();
}
// Адаптер классов: наследование исходного класса, реализация нового интерфейса.
class GasAdapter extends GasCylinder implements GasTarget {
    GasAdapter(double volume, double mass, double molar) { super(volume, mass, molar); }
    public void ModifVolume(double dV) {
        if (!Double.isFinite(dV)) throw new IllegalArgumentException("Неверное изменение объёма.");
        double next = Volume + dV; positive(next); Volume = next;
    }
    public double GetDp(int T0, int T1) { return GetPressure(T1) - GetPressure(T0); }
    public String Passport() { return "Паспорт баллона: " + super.toString(); }
}

enum TourKind { BEACH, EXCURSION, SKI }
enum Country { RUSSIA, TURKEY, AUSTRIA }
enum Meals { TWO, THREE, ALL_INCLUSIVE }
class TourOptions {
    final int days, stars;
    final Country country;
    final Meals meals;
    TourOptions(int days, Country country, int stars, Meals meals) {
        if (days < 1 || days > 365 || stars < 1 || stars > 5 || country == null || meals == null)
            throw new IllegalArgumentException("Неверные параметры путёвки.");
        this.days = days; this.country = country; this.stars = stars; this.meals = meals;
    }
}
class TourTariff {
    static BigDecimal calculate(TourOptions o, int activity) {
        BigDecimal factor = new BigDecimal("1.0");
        if (o.country == Country.TURKEY) factor = new BigDecimal("1.2");
        else if (o.country == Country.AUSTRIA) factor = new BigDecimal("1.6");
        int food = 800;
        if (o.meals == Meals.THREE) food = 1100;
        else if (o.meals == Meals.ALL_INCLUSIVE) food = 1800;
        long base = 10000L + o.days * (o.stars * 700L + food + activity);
        return BigDecimal.valueOf(base).multiply(factor);
    }
}
class BeachHoliday {
    BigDecimal calculate(TourOptions options) { return TourTariff.calculate(options, 500); }
}
class ExcursionHoliday {
    BigDecimal calculate(TourOptions options) { return TourTariff.calculate(options, 1500); }
}
class SkiHoliday {
    BigDecimal calculate(TourOptions options) { return TourTariff.calculate(options, 2500); }
}
class TourFacade {
    private final BeachHoliday beach = new BeachHoliday();
    private final ExcursionHoliday excursion = new ExcursionHoliday();
    private final SkiHoliday ski = new SkiHoliday();
    BigDecimal calculate(TourKind kind, TourOptions options) {
        if (kind == null || options == null) throw new IllegalArgumentException("Нет параметров.");
        if (kind == TourKind.BEACH) return beach.calculate(options);
        if (kind == TourKind.EXCURSION) return excursion.calculate(options);
        return ski.calculate(options);
    }
}
