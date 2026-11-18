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
        GasTarget gas = new GasAdapter(0.05, 0.32, 0.032);
        Console.WriteLine(gas.Passport());
        Console.WriteLine("Изменение давления 300 => 330 К: " + gas.GetDp(300, 330) + " Па");
        gas.ModifVolume(0.05); Console.WriteLine(gas.Passport());
        Console.WriteLine("После удвоения объёма: " + gas.GetDp(300, 330) + " Па");
        TourFacade facade = new TourFacade();
        TourOptions options = new TourOptions(7, Country.TURKEY, 4, Meals.ALL_INCLUSIVE);
        foreach (TourKind? kind in Enum.GetValues<TourKind>())
            Console.WriteLine(kind + ": " + facade.Calculate(kind, options) + " руб.");
        Console.WriteLine("Все тарифы учебные.");
    }

}

class GasCylinder {
    protected double Volume, Mass, Molar;
    public GasCylinder(double volume, double mass, double molar) {
        Positive(volume); Positive(mass); Positive(molar);
        Volume = volume; Mass = mass; Molar = molar;
    }
    public static void Positive(double value) {
        if (!double.IsFinite(value) || value <= 0)
            throw new ArgumentException("Нужно положительное конечное значение.");
    }
    public double AmountOfMatter() { return Mass / Molar; }
    public double GetPressure(int T) {
        Positive(T);
        // Единицы СИ: м3, кг, кг/моль, К; результат в Па.
        double pressure = AmountOfMatter() * 8.31 * T / Volume;
        if (!double.IsFinite(pressure)) throw new ArithmeticException("Переполнение давления.");
        return pressure;
    }
    public override string ToString() {
        return "V=" + Volume + " м3; m=" + Mass + " кг; M=" + Molar + " кг/моль";
    }
}
interface GasTarget {
    public void ModifVolume(double dV);
    public double GetDp(int T0, int T1);
    public string Passport();
}
// Адаптер классов: наследование исходного класса, реализация нового интерфейса.
// ADAPTER (классов): наследует GasCylinder и предоставляет интерфейс GasTarget.
class GasAdapter : GasCylinder, GasTarget {
    public GasAdapter(double volume, double mass, double molar) : base(volume, mass, molar) { }
    public void ModifVolume(double dV) {
        if (!double.IsFinite(dV)) throw new ArgumentException("Неверное изменение объёма.");
        double next = Volume + dV; Positive(next); Volume = next;
    }
    public double GetDp(int T0, int T1) { return GetPressure(T1) - GetPressure(T0); }
    public string Passport() { return "Паспорт баллона: " + base.ToString(); }
}

enum TourKind { BEACH, EXCURSION, SKI }
enum Country { RUSSIA, TURKEY, AUSTRIA }
enum Meals { TWO, THREE, ALL_INCLUSIVE }
class TourOptions {
    public readonly int days, stars;
    public readonly Country? country;
    public readonly Meals? meals;
    public TourOptions(int days, Country? country, int stars, Meals? meals) {
        if (days < 1 || days > 365 || stars < 1 || stars > 5 || country == null || meals == null)
            throw new ArgumentException("Неверные параметры путёвки.");
        this.days = days; this.country = country; this.stars = stars; this.meals = meals;
    }
}
class TourTariff {
    public static decimal Calculate(TourOptions o, int activity) {
        decimal factor = 1.0m;
        if (o.country == Country.TURKEY) factor = 1.2m;
        else if (o.country == Country.AUSTRIA) factor = 1.6m;
        int food = 800;
        if (o.meals == Meals.THREE) food = 1100;
        else if (o.meals == Meals.ALL_INCLUSIVE) food = 1800;
        long amount = 10000L + o.days * (o.stars * 700L + food + activity);
        return amount * factor;
    }
}
class BeachHoliday {
    public decimal Calculate(TourOptions options) { return TourTariff.Calculate(options, 500); }
}
class ExcursionHoliday {
    public decimal Calculate(TourOptions options) { return TourTariff.Calculate(options, 1500); }
}
class SkiHoliday {
    public decimal Calculate(TourOptions options) { return TourTariff.Calculate(options, 2500); }
}
// FACADE: единый Calculate скрывает три подсистемы расчёта путёвок.
class TourFacade {
    private readonly BeachHoliday beach = new BeachHoliday();
    private readonly ExcursionHoliday excursion = new ExcursionHoliday();
    private readonly SkiHoliday ski = new SkiHoliday();
    public decimal Calculate(TourKind? kind, TourOptions options) {
        if (kind == null || options == null) throw new ArgumentException("Нет параметров.");
        if (kind == TourKind.BEACH) return beach.Calculate(options);
        if (kind == TourKind.EXCURSION) return excursion.Calculate(options);
        return ski.Calculate(options);
    }
}
