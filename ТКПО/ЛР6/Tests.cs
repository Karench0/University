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
        ElevatorModel model = new ElevatorModel(0);
        ElevatorController controller = new ElevatorController(model);
        StringWriter first = new StringWriter();
        StringWriter second = new StringWriter();
        CompactView compact = new CompactView(model, first);
        new DetailView(model, second);
        CounterObserver count = new CounterObserver();
        model.AddObserver(count); model.AddObserver(count);
        controller.Execute("load 500");
        Check(model.GetCargo() == 500 && count.count == 1, "команда меняет модель, один сигнал");
        Check(first.ToString().Contains("500"), "первый View обновился");
        Check(second.ToString().Contains("500.0/1000.0"), "второй View обновился");
        controller.Execute("call 3"); controller.Execute("step"); controller.Execute("step");
        Check(model.GetFloor() == 3 && model.GetState().Equals("Покой"), "движение через Controller");
        controller.Execute("unload 500"); controller.Execute("load 1001");
        Check(model.GetState().Equals("Перегружен"), "State сохранён в MVC");
        controller.Execute("unload 1001"); Near(0, model.GetCargo(), "снятие перегрузки");
        int before = count.count;
        foreach (string command in new string[] {"call 0", "load -1", "load NaN", "load Infinity",
                "load abc", "step extra", "???", ""}) controller.Execute(command);
        Check(count.count == before && model.GetCargo() == 0, "ошибочные команды не меняют модель");
        controller.Execute("load 0,5"); Near(0.5, model.GetCargo(), "десятичная запятая");
        string oldFirst = first.ToString();
        model.RemoveObserver(compact); controller.Execute("unload 0.5");
        Check(first.ToString().Equals(oldFirst), "отписка первого View");
        Check(second.ToString().Contains("0.0/1000.0"), "второй View работает");
        before = count.count; model.Load(1);
        Check(count.count == before + 1, "прямое изменение Model уведомляет View");
        ElevatorModel b = new ElevatorModel(1); ElevatorController bc = new ElevatorController(b);
        bc.Execute("call 2"); bc.Execute("step");
        Check(b.GetState().Equals("Нет питания"), "MVC отключение");
        bc.Execute("power"); Check(b.GetState().Equals("Движение"), "MVC восстановление");
        bc.Execute("load 1"); Check(b.GetState().Equals("Авария"), "MVC авария");
        bc.Execute("power"); Check(b.GetState().Equals("Авария"), "авария не ремонтируется питанием");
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
    private static void Summary() {
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }

    private class CounterObserver : Observer {
        public int count;
        public void Update() { count++; }
    }
}
