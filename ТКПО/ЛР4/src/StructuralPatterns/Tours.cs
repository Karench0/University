namespace StructuralPatterns;
// Учебные тарифы в рублях; это не рыночные предложения.
internal static class TourTariff
{
    public static decimal Calculate(TourOptions options, decimal activityPerDay)
    {
        decimal factor = 1m;
        if (options.Country == Country.Turkey) factor = 1.2m;
        else if (options.Country == Country.Austria) factor = 1.6m;
        decimal food = 800m;
        if (options.Meals == Meals.Three) food = 1100m;
        else if (options.Meals == Meals.AllInclusive) food = 1800m;
        return (10000m + options.Days *
            (options.Stars * 700m + food + activityPerDay)) * factor;
    }
}
internal class BeachHoliday
{
    public decimal Calculate(TourOptions options) => TourTariff.Calculate(options, 500m);
}
internal class ExcursionHoliday
{
    public decimal Calculate(TourOptions options) => TourTariff.Calculate(options, 1500m);
}
internal class SkiHoliday
{
    public decimal Calculate(TourOptions options) => TourTariff.Calculate(options, 2500m);
}
