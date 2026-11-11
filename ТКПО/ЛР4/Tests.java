import java.math.BigDecimal;

public class Tests {
    public static void main(String[] args) {
        tests();
        summary();
    }

    private static void tests() {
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

    private static int checks;
    private static void check(boolean value, String name) {
        if (!value) throw new AssertionError(name);
        checks++;
        System.out.println("PASS: " + name);
    }
    private static void near(double expected, double actual, String name) {
        check(Double.isFinite(actual) && Math.abs(expected - actual)
                <= 1e-8 * Math.max(1, Math.abs(expected)), name);
    }
    private static void badArgument(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalArgumentException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонён аргумент: " + name);
    }
    private static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }
}
