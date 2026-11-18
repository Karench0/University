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
        string[] flags = args;
        ElevatorModel model = new ElevatorModel(flags.Contains("--blackout") ? 1 : 0);
        CompactView compact = new CompactView(model, Console.Out);
        DetailView detail = new DetailView(model, Console.Out);
        ElevatorController controller = new ElevatorController(model);
        compact.Update(); detail.Update();
        if (flags.Contains("--demo")) {
            foreach (string command in new string[] {"load 500", "call 3", "step", "step",
                    "unload 500", "load 1001", "call 2", "unload 1001", "call 4", "load 1", "power"}) {
                Console.WriteLine("> " + command);
                Console.WriteLine(controller.Execute(command));
            }
        } else {
            Console.WriteLine("Команды: call этаж, load кг, unload кг, step, power, exit");
            string command;
            while ((command = Console.ReadLine()) != null) {
                command = command.Trim();
                if (command.Equals("exit")) break;
                Console.WriteLine(controller.Execute(command));
            }
        }
        model.RemoveObserver(compact); model.RemoveObserver(detail);
    }

}

// OBSERVER: представления подписываются на модель и получают Update автоматически.
interface Observer { void Update(); }

class Observable {
    private readonly List<Observer> observers = new List<Observer>();
    public void AddObserver(Observer observer) {
        if (observer == null) throw new ArgumentException("Нет наблюдателя.");
        if (!observers.Contains(observer)) observers.Add(observer);
    }
    public void RemoveObserver(Observer observer) { observers.Remove(observer); }
    protected void NotifyObservers() {
        foreach (Observer observer in new List<Observer>(observers)) observer.Update();
    }
}

// MVC — MODEL: данные и логика лифта; после операции уведомляет наблюдателей.
class ElevatorModel : Observable {
    private readonly Elevator elevator;
    public ElevatorModel(double probability) { elevator = new Elevator(1000, probability); }
    public int GetFloor() { return elevator.GetFloor(); }
    public int GetTarget() { return elevator.GetTarget(); }
    public double GetCargo() { return elevator.GetCargo(); }
    public double GetCapacity() { return elevator.GetCapacity(); }
    public string GetState() { return elevator.GetState(); }
    public string GetMessage() { return elevator.GetMessage(); }
    // После обработки команды модель сама уведомляет все представления.
    public void Call(int floor) { elevator.Call(floor); NotifyObservers(); }
    public void Load(double mass) { elevator.Load(mass); NotifyObservers(); }
    public void Unload(double mass) { elevator.Unload(mass); NotifyObservers(); }
    public void RestorePower() { elevator.RestorePower(); NotifyObservers(); }
    public void Advance() { elevator.Advance(); NotifyObservers(); }
}

// MVC — VIEW: читает модель и отображает её, не меняя логику лифта.
class CompactView : Observer {
    private readonly ElevatorModel model;
    private readonly TextWriter output;
    public CompactView(ElevatorModel model, TextWriter output) {
        this.model = model; this.output = output; model.AddObserver(this);
    }
    public void Update() {
        output.WriteLine("[Кратко] " + model.GetState() + "; этаж " + model.GetFloor()
                + "; груз " + model.GetCargo() + " кг");
    }
}

// MVC — второе VIEW: подробное отображение той же модели.
class DetailView : Observer {
    private readonly ElevatorModel model;
    private readonly TextWriter output;
    public DetailView(ElevatorModel model, TextWriter output) {
        this.model = model; this.output = output; model.AddObserver(this);
    }
    public void Update() {
        output.WriteLine("[Подробно] " + model.GetFloor() + " => " + model.GetTarget()
                + "; " + model.GetCargo().ToString("F1") + "/" + model.GetCapacity().ToString("F1") + " кг; " + model.GetState());
        output.WriteLine("Сообщение: " + model.GetMessage());
    }
}

// MVC — CONTROLLER: разбирает ввод и вызывает модель, не обновляет View напрямую.
class ElevatorController {
    private readonly ElevatorModel model;
    public ElevatorController(ElevatorModel model) { this.model = model; }
    public string Execute(string command) {
        string[] p = Regex.Split(command.Trim(), @"\s+");
        try {
            if (p.Length == 2 && p[0].Equals("call")) model.Call(int.Parse(p[1]));
            else if (p.Length == 2 && p[0].Equals("load"))
                model.Load(double.Parse(p[1].Replace(',', '.')));
            else if (p.Length == 2 && p[0].Equals("unload"))
                model.Unload(double.Parse(p[1].Replace(',', '.')));
            else if (p.Length == 1 && p[0].Equals("step")) model.Advance();
            else if (p.Length == 1 && p[0].Equals("power")) model.RestorePower();
            else return "Команды: call этаж, load кг, unload кг, step, power, exit";
            return "Команда обработана.";
        } catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException) { return "Неверное значение: " + ex.Message; }
    }
}

// STATE внутри модели: поведение лифта определяется объектом текущего состояния.
interface ElevatorState {
    public string Name();
    public void Call(Elevator e, int floor);
    public void Load(Elevator e, double mass);
    public void Unload(Elevator e, double mass);
    public void RestorePower(Elevator e);
    public void Advance(Elevator e);
}

// STATE: контекст хранит данные и передаёт операции текущему state.
class Elevator {
    private ElevatorState state = new IdleState();
    private readonly Random random;
    private readonly double capacity, probability;
    private readonly int topFloor;
    private int floor = 1, target = 1;
    private double cargo;
    private string message = "Лифт готов.";
    public Elevator(double capacity, double probability) : this(capacity, probability, 10, 18) { }
    public Elevator(double capacity, double probability, int topFloor, int seed) {
        Positive(capacity);
        if (!double.IsFinite(probability) || probability < 0 || probability > 1 || topFloor < 1)
            throw new ArgumentException("Неверная вероятность или число этажей.");
        this.capacity = capacity; this.probability = probability; this.topFloor = topFloor;
        random = new Random(seed);
    }
    public int GetFloor() { return floor; }
    public int GetTarget() { return target; }
    public double GetCargo() { return cargo; }
    public double GetCapacity() { return capacity; }
    public double GetProbability() { return probability; }
    public string GetState() { return state.Name(); }
    public string GetMessage() { return message; }
    public static void Positive(double value) {
        if (!double.IsFinite(value) || value <= 0)
            throw new ArgumentException("Масса должна быть конечной и больше нуля.");
    }
    // Контекст передаёт операции текущему объекту состояния.
    public void Call(int floor) {
        if (floor < 1 || floor > topFloor) throw new ArgumentException("Этаж вне здания.");
        state.Call(this, floor);
    }
    public void Load(double mass) { Positive(mass); state.Load(this, mass); }
    public void Unload(double mass) { Positive(mass); state.Unload(this, mass); }
    public void RestorePower() { state.RestorePower(this); }
    public void Advance() { state.Advance(this); }
    public void Say(string text) { message = text; }
    public void Change(ElevatorState next, string text) { state = next; Say(text); }
    public void Start(int requestedFloor) {
        target = requestedFloor;
        if (target == floor) Say("Лифт уже на этом этаже.");
        else Change(new MovingState(), "Начато движение.");
    }
    public void AddCargo(double mass) {
        double sum = cargo + mass;
        if (!double.IsFinite(sum)) throw new ArgumentException("Слишком большая масса.");
        cargo = sum;
        if (cargo > capacity) Change(new OverloadedState(), "Перегрузка. Движение запрещено.");
        else Say("Груз загружен.");
    }
    public void RemoveCargo(double mass) {
        if (mass > cargo) { Say("Нельзя разгрузить больше имеющегося груза."); return; }
        cargo -= mass;
        if (cargo <= capacity) Change(new IdleState(), "Груз разгружен. Перегрузки нет.");
        else Say("Часть груза снята, перегрузка сохраняется.");
    }
    public void MoveOneFloor() {
        // Сбой проверяется перед шагом: этаж и цель при сбое не меняются.
        if (random.NextDouble() < probability) {
            Change(new NoPowerState(), "Питание отключено. Цель сохранена."); return;
        }
        floor += target > floor ? 1 : -1;
        if (floor == target) Change(new IdleState(), "Прибытие на этаж.");
        else Say("Пройден один этаж.");
    }
    public void Resume() {
        if (floor == target) Change(new IdleState(), "Питание восстановлено.");
        else Change(new MovingState(), "Питание восстановлено, движение продолжено.");
    }
    public override string ToString() {
        return GetState() + ": этаж " + floor + ", цель " + target + ", груз "
                + cargo + "/" + capacity + " кг. " + message;
    }
}

abstract class BaseState : ElevatorState {
    public abstract string Name();
    public virtual void Call(Elevator e, int floor) { e.Say("Вызов запрещён: " + Name()); }
    public virtual void Load(Elevator e, double mass) { e.Say("Загрузка запрещена: " + Name()); }
    public virtual void Unload(Elevator e, double mass) { e.Say("Разгрузка запрещена: " + Name()); }
    public virtual void RestorePower(Elevator e) { e.Say("Восстановление питания не требуется: " + Name()); }
    public virtual void Advance(Elevator e) { e.Say("Шаг движения невозможен: " + Name()); }
}
class IdleState : BaseState {
    public override string Name() { return "Покой"; }
    public override void Call(Elevator e, int floor) { e.Start(floor); }
    public override void Load(Elevator e, double mass) { e.AddCargo(mass); }
    public override void Unload(Elevator e, double mass) { e.RemoveCargo(mass); }
}
class MovingState : BaseState {
    public override string Name() { return "Движение"; }
    public override void Advance(Elevator e) { e.MoveOneFloor(); }
    public override void Load(Elevator e, double mass) {
        e.Change(new EmergencyState(), "Авария: попытка загрузки в движении.");
    }
    public override void Unload(Elevator e, double mass) {
        e.Change(new EmergencyState(), "Авария: попытка разгрузки в движении.");
    }
}
class OverloadedState : BaseState {
    public override string Name() { return "Перегружен"; }
    public override void Unload(Elevator e, double mass) { e.RemoveCargo(mass); }
}
class NoPowerState : BaseState {
    public override string Name() { return "Нет питания"; }
    public override void RestorePower(Elevator e) { e.Resume(); }
}
class EmergencyState : BaseState {
    public override string Name() { return "Авария"; }
    public override void RestorePower(Elevator e) { e.Say("Нужен техник. Включение питания не устраняет аварию."); }
}
