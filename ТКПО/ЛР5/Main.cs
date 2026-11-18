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
        Elevator e = new Elevator(1000, 0);
        Show(e);
        e.Load(500); Show(e);
        e.Call(3); Show(e);
        e.Advance(); Show(e); e.Advance(); Show(e);
        e.Unload(200); Show(e); e.Load(800); Show(e);
        e.Call(5); Show(e); e.Unload(100); Show(e);
        e.Unload(1000); Show(e);
        Console.WriteLine("Отдельный опыт: вероятность отключения равна 1.");
        Elevator blackout = new Elevator(1000, 1);
        blackout.Call(2); Show(blackout); blackout.Advance(); Show(blackout);
        blackout.Load(10); Show(blackout); blackout.RestorePower(); Show(blackout);
        Console.WriteLine("При p=1 следующий шаг снова отключит питание.");
        Console.WriteLine("Отдельный опыт: авария.");
        e.Call(5); Show(e); e.Load(1); Show(e); e.RestorePower(); Show(e);
    }
    public static void Show(Elevator e) { Console.WriteLine(e); }

}

// STATE: у каждого состояния свои реакции на одни и те же операции.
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
