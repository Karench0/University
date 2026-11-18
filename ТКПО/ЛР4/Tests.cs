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
        GasAdapter gas = new GasAdapter(0.05, 0.32, 0.032);
        Near(10, gas.AmountOfMatter(), "количество вещества");
        Near(498600, gas.GetPressure(300), "давление по СИ");
        Near(49860, gas.GetDp(300, 330), "рост давления");
        Near(-49860, gas.GetDp(330, 300), "снижение давления");
        Near(0, gas.GetDp(300, 300), "температура не меняется");
        gas.ModifVolume(0.05); Near(249300, gas.GetPressure(300), "удвоение объёма");
        BadArgument(() => gas.ModifVolume(-0.1), "нулевой итоговый объём");
        Near(249300, gas.GetPressure(300), "ошибка не меняет объём");
        foreach (double value in new double[] {0, -1, double.NaN, double.PositiveInfinity}) {
            BadArgument(() => new GasCylinder(value, 1, 1), "неверный объём");
            BadArgument(() => new GasCylinder(1, value, 1), "неверная масса");
            BadArgument(() => new GasCylinder(1, 1, value), "неверная молярная масса");
        }
        BadArgument(() => gas.GetPressure(0), "абсолютный ноль");
        BadArgument(() => gas.GetDp(-1, 300), "отрицательная температура");
        BadArgument(() => gas.ModifVolume(double.NaN), "NaN изменения объёма");
        TourFacade f = new TourFacade();
        TourOptions o = new TourOptions(7, Country.TURKEY, 4, Meals.ALL_INCLUSIVE);
        Check(f.Calculate(TourKind.BEACH, o).CompareTo(54840m) == 0, "цена пляжа");
        Check(f.Calculate(TourKind.EXCURSION, o).CompareTo(63240m) == 0, "цена экскурсии");
        Check(f.Calculate(TourKind.SKI, o).CompareTo(71640m) == 0, "цена лыж");
        Check(f.Calculate(TourKind.BEACH, new TourOptions(1, Country.RUSSIA, 1, Meals.TWO))
                .CompareTo(12000m) == 0, "минимальная путёвка");
        Check(f.Calculate(TourKind.SKI, new TourOptions(365, Country.AUSTRIA, 5, Meals.THREE))
                .CompareTo(4162400m) == 0, "верхние границы");
        foreach (int days in new int[] {0, -1, 366})
            BadArgument(() => new TourOptions(days, Country.RUSSIA, 3, Meals.TWO), "длительность");
        foreach (int stars in new int[] {0, 6})
            BadArgument(() => new TourOptions(1, Country.RUSSIA, stars, Meals.TWO), "звёзды");
        BadArgument(() => new TourOptions(1, null, 3, Meals.TWO), "нет страны");
        BadArgument(() => new TourOptions(1, Country.RUSSIA, 3, null), "нет питания");
        BadArgument(() => f.Calculate(null, o), "нет типа путёвки");
        BadArgument(() => f.Calculate(TourKind.BEACH, null), "нет параметров");
    }

    private static int checks;
    private static void Check(bool value, string name) {
        if (!value) throw new Exception(name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }
    private static void Near(double expected, double actual, string name) {
        Check(double.IsFinite(actual) && Math.Abs(expected - actual)
                <= 1e-8 * Math.Max(1, Math.Abs(expected)), name);
    }
    private static void BadArgument(Action action, string name) {
        try { action.Invoke(); }
        catch (ArgumentException) { Check(true, name); return; }
        throw new Exception("Не отклонён аргумент: " + name);
    }
    private static void Summary() {
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }
}
