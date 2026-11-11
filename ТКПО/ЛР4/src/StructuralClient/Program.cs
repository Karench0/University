using System.Text;
using StructuralPatterns;
Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--test")) return Checks.Check.Run(SelfTests.Run);
IGasTarget gas = new GasAdapter(0.05, 0.32, 0.032);
Console.WriteLine(gas.Passport());
Console.WriteLine($"Изменение давления 300 -> 330 К: {gas.GetDp(300, 330):F2} Па");
gas.ModifVolume(0.05);
Console.WriteLine(gas.Passport());
Console.WriteLine($"После увеличения объема: {gas.GetDp(300, 330):F2} Па");
var facade = new TourFacade();
var options = new TourOptions(7, Country.Turkey, 4, Meals.AllInclusive);
foreach (TourKind kind in Enum.GetValues<TourKind>())
    Console.WriteLine($"{kind}, 7 дней, Турция, 4*, всё включено: {facade.Calculate(kind, options):F2} руб.");
Console.WriteLine("Тарифы учебные.");
return 0;
