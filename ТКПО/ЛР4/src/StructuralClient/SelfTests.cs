using Checks;
using StructuralPatterns;
public static class SelfTests
{
    public static void Run()
    {
        var gas = new GasAdapter(0.05, 0.32, 0.032);
        Check.Near(10, gas.AmountOfMatter(), "количество вещества");
        Check.Near(498600, gas.GetPressure(300), "давление по СИ");
        Check.Near(49860, gas.GetDp(300,330), "рост давления");
        Check.Near(-49860, gas.GetDp(330,300), "снижение давления");
        Check.Near(0, gas.GetDp(300,300), "температура не меняется");
        gas.ModifVolume(0.05);
        Check.Near(249300, gas.GetPressure(300), "удвоение объема");
        Check.Throws<ArgumentOutOfRangeException>(()=>gas.ModifVolume(-0.1), "нулевой итоговый объем");
        Check.Near(249300,gas.GetPressure(300),"ошибка не меняет объем");
        foreach (double value in new[] {0.0,-1,double.NaN,double.PositiveInfinity})
        {
            Check.Throws<ArgumentOutOfRangeException>(()=>new GasCylinder(value,1,1),"неверный объем");
            Check.Throws<ArgumentOutOfRangeException>(()=>new GasCylinder(1,value,1),"неверная масса");
            Check.Throws<ArgumentOutOfRangeException>(()=>new GasCylinder(1,1,value),"неверная молярная масса");
        }
        Check.Throws<ArgumentOutOfRangeException>(()=>gas.GetPressure(0),"абсолютный ноль");
        Check.Throws<ArgumentOutOfRangeException>(()=>gas.GetDp(-1,300),"отрицательная температура");
        Check.Throws<ArgumentOutOfRangeException>(()=>gas.ModifVolume(double.NaN),"NaN при изменении");
        var facade = new TourFacade();
        var options = new TourOptions(7,Country.Turkey,4,Meals.AllInclusive);
        Check.True(facade.Calculate(TourKind.Beach,options)==54840m,"пляж ручной расчет");
        Check.True(facade.Calculate(TourKind.Excursion,options)==63240m,"экскурсия ручной расчет");
        Check.True(facade.Calculate(TourKind.Ski,options)==71640m,"лыжи ручной расчет");
        Check.True(facade.Calculate(TourKind.Beach,new(1,Country.Russia,1,Meals.Two))==12000m,"минимальная путевка");
        Check.True(facade.Calculate(TourKind.Ski,new(365,Country.Austria,5,Meals.Three))==4162400m,"верхние границы");
        foreach(int days in new[]{0,-1,366})
            Check.Throws<ArgumentOutOfRangeException>(()=>new TourOptions(days,Country.Russia,3,Meals.Two),"неверная длительность");
        foreach(int stars in new[]{0,6})
            Check.Throws<ArgumentOutOfRangeException>(()=>new TourOptions(1,Country.Russia,stars,Meals.Two),"неверные звезды");
        Check.Throws<ArgumentOutOfRangeException>(()=>new TourOptions(1,(Country)99,3,Meals.Two),"неверная страна");
        Check.Throws<ArgumentOutOfRangeException>(()=>new TourOptions(1,Country.Russia,3,(Meals)99),"неверное питание");
        Check.Throws<ArgumentOutOfRangeException>(()=>facade.Calculate((TourKind)99,options),"неверный вид отдыха");
    }
}
