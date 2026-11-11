import java.math.BigDecimal;

public class Main {
    public static void main(String[] args) {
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
