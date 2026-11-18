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
        Elevator e = new Elevator(1000, 0);
        Check(e.GetState().Equals("Покой") && e.GetFloor() == 1, "начальное состояние");
        e.Call(1); Check(e.GetState().Equals("Покой"), "вызов на свой этаж");
        e.Load(1000); Near(1000, e.GetCargo(), "ровно грузоподъёмность");
        e.Call(3); Check(e.GetState().Equals("Движение"), "начало движения");
        e.Call(5); Check(e.GetTarget() == 3, "новый вызов отклонён");
        e.Advance(); Check(e.GetFloor() == 2 && e.GetState().Equals("Движение"), "один шаг");
        e.Advance(); Check(e.GetFloor() == 3 && e.GetState().Equals("Покой"), "прибытие");
        e.Call(1); e.Advance(); e.Advance(); Check(e.GetFloor() == 1, "движение вниз");
        e.Load(1); Check(e.GetState().Equals("Перегружен"), "перегрузка");
        e.Call(2); e.Load(50); e.Advance();
        Check(e.GetCargo() == 1001 && e.GetFloor() == 1, "запреты перегруженного лифта");
        e.Unload(0.5); Check(e.GetState().Equals("Перегружен"), "частичная разгрузка");
        e.Unload(0.5); Check(e.GetState().Equals("Покой"), "снятие перегрузки на границе");
        e.Unload(1001); Near(1000, e.GetCargo(), "избыточная разгрузка отклонена");
        e.Unload(1000); Near(0, e.GetCargo(), "полная разгрузка");
        e.RestorePower(); e.Advance(); Check(e.GetState().Equals("Покой"), "команды в покое");
        Elevator b = new Elevator(1000, 1);
        b.Call(3); b.Advance();
        Check(b.GetState().Equals("Нет питания") && b.GetFloor() == 1, "гарантированный сбой");
        b.Call(5); b.Load(1); b.Unload(1); b.Advance();
        Check(b.GetTarget() == 3 && b.GetCargo() == 0, "блокировки без питания");
        b.RestorePower(); Check(b.GetState().Equals("Движение"), "восстановление");
        b.Advance(); Check(b.GetState().Equals("Нет питания"), "повторный сбой при p=1");
        foreach (bool load in new bool[] {true, false}) {
            Elevator a = new Elevator(1000, 0); a.Call(2);
            if (load) a.Load(1); else a.Unload(1);
            Check(a.GetState().Equals("Авария"), "загрузка или разгрузка в движении");
            a.Call(3); a.Load(1); a.Unload(1); a.RestorePower(); a.Advance();
            Check(a.GetState().Equals("Авария") && a.GetFloor() == 1 && a.GetCargo() == 0,
                    "авария фиксируется");
        }
        foreach (double value in new double[] {0, -1, double.NaN, double.PositiveInfinity}) {
            BadArgument(() => e.Load(value), "неверная загрузка");
            BadArgument(() => e.Unload(value), "неверная разгрузка");
            BadArgument(() => new Elevator(value, 0), "неверная грузоподъёмность");
        }
        foreach (double p in new double[] {-0.1, 1.1, double.NaN, double.PositiveInfinity})
            BadArgument(() => new Elevator(1000, p), "неверная вероятность");
        BadArgument(() => e.Call(0), "нулевой этаж");
        BadArgument(() => e.Call(11), "этаж выше здания");
        BadArgument(() => new Elevator(1000, 0, 0, 1), "неверное число этажей");
        Check(e.GetCargo() == 0 && e.GetFloor() == 1, "ошибки не меняют данные");
        Elevator x = new Elevator(1000, 0.5, 10, 18), y = new Elevator(1000, 0.5, 10, 18);
        x.Call(10); y.Call(10); bool same = true;
        for (int i = 0; i < 30; i++) {
            x.Advance(); y.Advance();
            same = same && x.GetFloor() == y.GetFloor() && x.GetState().Equals(y.GetState());
            x.RestorePower(); y.RestorePower();
        }
        Check(same, "воспроизводимость вероятностной модели");
        Check(x.GetFloor() == 10 && x.GetState().Equals("Покой"), "прибытие после восстановления");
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
