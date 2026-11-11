import java.util.*;

public class Main {
    public static void main(String[] args) {
        Elevator e = new Elevator(1000, 0);
        show(e);
        e.load(500); show(e);
        e.call(3); show(e);
        e.advance(); show(e); e.advance(); show(e);
        e.unload(200); show(e); e.load(800); show(e);
        e.call(5); show(e); e.unload(100); show(e);
        e.unload(1000); show(e);
        System.out.println("Отдельный опыт: вероятность отключения равна 1.");
        Elevator blackout = new Elevator(1000, 1);
        blackout.call(2); show(blackout); blackout.advance(); show(blackout);
        blackout.load(10); show(blackout); blackout.restorePower(); show(blackout);
        System.out.println("При p=1 следующий шаг снова отключит питание.");
        System.out.println("Отдельный опыт: авария.");
        e.call(5); show(e); e.load(1); show(e); e.restorePower(); show(e);
    }
    static void show(Elevator e) { System.out.println(e); }

}

interface ElevatorState {
    String name();
    void call(Elevator e, int floor);
    void load(Elevator e, double mass);
    void unload(Elevator e, double mass);
    void restorePower(Elevator e);
    void advance(Elevator e);
}

class Elevator {
    private ElevatorState state = new IdleState();
    private final Random random;
    private final double capacity, probability;
    private final int topFloor;
    private int floor = 1, target = 1;
    private double cargo;
    private String message = "Лифт готов.";
    Elevator(double capacity, double probability) { this(capacity, probability, 10, 18); }
    Elevator(double capacity, double probability, int topFloor, int seed) {
        positive(capacity);
        if (!Double.isFinite(probability) || probability < 0 || probability > 1 || topFloor < 1)
            throw new IllegalArgumentException("Неверная вероятность или число этажей.");
        this.capacity = capacity; this.probability = probability; this.topFloor = topFloor;
        random = new Random(seed);
    }
    int getFloor() { return floor; }
    int getTarget() { return target; }
    double getCargo() { return cargo; }
    double getCapacity() { return capacity; }
    double getProbability() { return probability; }
    String getState() { return state.name(); }
    String getMessage() { return message; }
    static void positive(double value) {
        if (!Double.isFinite(value) || value <= 0)
            throw new IllegalArgumentException("Масса должна быть конечной и больше нуля.");
    }
    // Контекст передаёт операции текущему объекту состояния.
    void call(int floor) {
        if (floor < 1 || floor > topFloor) throw new IllegalArgumentException("Этаж вне здания.");
        state.call(this, floor);
    }
    void load(double mass) { positive(mass); state.load(this, mass); }
    void unload(double mass) { positive(mass); state.unload(this, mass); }
    void restorePower() { state.restorePower(this); }
    void advance() { state.advance(this); }
    void say(String text) { message = text; }
    void change(ElevatorState next, String text) { state = next; say(text); }
    void start(int requestedFloor) {
        target = requestedFloor;
        if (target == floor) say("Лифт уже на этом этаже.");
        else change(new MovingState(), "Начато движение.");
    }
    void addCargo(double mass) {
        double sum = cargo + mass;
        if (!Double.isFinite(sum)) throw new IllegalArgumentException("Слишком большая масса.");
        cargo = sum;
        if (cargo > capacity) change(new OverloadedState(), "Перегрузка. Движение запрещено.");
        else say("Груз загружен.");
    }
    void removeCargo(double mass) {
        if (mass > cargo) { say("Нельзя разгрузить больше имеющегося груза."); return; }
        cargo -= mass;
        if (cargo <= capacity) change(new IdleState(), "Груз разгружен. Перегрузки нет.");
        else say("Часть груза снята, перегрузка сохраняется.");
    }
    void moveOneFloor() {
        // Сбой проверяется перед шагом: этаж и цель при сбое не меняются.
        if (random.nextDouble() < probability) {
            change(new NoPowerState(), "Питание отключено. Цель сохранена."); return;
        }
        floor += target > floor ? 1 : -1;
        if (floor == target) change(new IdleState(), "Прибытие на этаж.");
        else say("Пройден один этаж.");
    }
    void resume() {
        if (floor == target) change(new IdleState(), "Питание восстановлено.");
        else change(new MovingState(), "Питание восстановлено, движение продолжено.");
    }
    public String toString() {
        return getState() + ": этаж " + floor + ", цель " + target + ", груз "
                + cargo + "/" + capacity + " кг. " + message;
    }
}

abstract class BaseState implements ElevatorState {
    public abstract String name();
    public void call(Elevator e, int floor) { e.say("Вызов запрещён: " + name()); }
    public void load(Elevator e, double mass) { e.say("Загрузка запрещена: " + name()); }
    public void unload(Elevator e, double mass) { e.say("Разгрузка запрещена: " + name()); }
    public void restorePower(Elevator e) { e.say("Восстановление питания не требуется: " + name()); }
    public void advance(Elevator e) { e.say("Шаг движения невозможен: " + name()); }
}
class IdleState extends BaseState {
    public String name() { return "Покой"; }
    public void call(Elevator e, int floor) { e.start(floor); }
    public void load(Elevator e, double mass) { e.addCargo(mass); }
    public void unload(Elevator e, double mass) { e.removeCargo(mass); }
}
class MovingState extends BaseState {
    public String name() { return "Движение"; }
    public void advance(Elevator e) { e.moveOneFloor(); }
    public void load(Elevator e, double mass) {
        e.change(new EmergencyState(), "Авария: попытка загрузки в движении.");
    }
    public void unload(Elevator e, double mass) {
        e.change(new EmergencyState(), "Авария: попытка разгрузки в движении.");
    }
}
class OverloadedState extends BaseState {
    public String name() { return "Перегружен"; }
    public void unload(Elevator e, double mass) { e.removeCargo(mass); }
}
class NoPowerState extends BaseState {
    public String name() { return "Нет питания"; }
    public void restorePower(Elevator e) { e.resume(); }
}
class EmergencyState extends BaseState {
    public String name() { return "Авария"; }
    public void restorePower(Elevator e) { e.say("Нужен техник. Включение питания не устраняет аварию."); }
}
