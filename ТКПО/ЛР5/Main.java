import java.util.*;

public class Main {
    public static void main(String[] args) {
        if (args.length > 0 && args[0].equals("--test")) {
            tests(); summary(); return;
        }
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
    static void tests() {
        Elevator e = new Elevator(1000, 0);
        check(e.getState().equals("Покой") && e.getFloor() == 1, "начальное состояние");
        e.call(1); check(e.getState().equals("Покой"), "вызов на свой этаж");
        e.load(1000); near(1000, e.getCargo(), "ровно грузоподъёмность");
        e.call(3); check(e.getState().equals("Движение"), "начало движения");
        e.call(5); check(e.getTarget() == 3, "новый вызов отклонён");
        e.advance(); check(e.getFloor() == 2 && e.getState().equals("Движение"), "один шаг");
        e.advance(); check(e.getFloor() == 3 && e.getState().equals("Покой"), "прибытие");
        e.call(1); e.advance(); e.advance(); check(e.getFloor() == 1, "движение вниз");
        e.load(1); check(e.getState().equals("Перегружен"), "перегрузка");
        e.call(2); e.load(50); e.advance();
        check(e.getCargo() == 1001 && e.getFloor() == 1, "запреты перегруженного лифта");
        e.unload(0.5); check(e.getState().equals("Перегружен"), "частичная разгрузка");
        e.unload(0.5); check(e.getState().equals("Покой"), "снятие перегрузки на границе");
        e.unload(1001); near(1000, e.getCargo(), "избыточная разгрузка отклонена");
        e.unload(1000); near(0, e.getCargo(), "полная разгрузка");
        e.restorePower(); e.advance(); check(e.getState().equals("Покой"), "команды в покое");
        Elevator b = new Elevator(1000, 1);
        b.call(3); b.advance();
        check(b.getState().equals("Нет питания") && b.getFloor() == 1, "гарантированный сбой");
        b.call(5); b.load(1); b.unload(1); b.advance();
        check(b.getTarget() == 3 && b.getCargo() == 0, "блокировки без питания");
        b.restorePower(); check(b.getState().equals("Движение"), "восстановление");
        b.advance(); check(b.getState().equals("Нет питания"), "повторный сбой при p=1");
        for (boolean load : new boolean[] {true, false}) {
            Elevator a = new Elevator(1000, 0); a.call(2);
            if (load) a.load(1); else a.unload(1);
            check(a.getState().equals("Авария"), "загрузка или разгрузка в движении");
            a.call(3); a.load(1); a.unload(1); a.restorePower(); a.advance();
            check(a.getState().equals("Авария") && a.getFloor() == 1 && a.getCargo() == 0,
                    "авария фиксируется");
        }
        for (double value : new double[] {0, -1, Double.NaN, Double.POSITIVE_INFINITY}) {
            badArgument(() -> e.load(value), "неверная загрузка");
            badArgument(() -> e.unload(value), "неверная разгрузка");
            badArgument(() -> new Elevator(value, 0), "неверная грузоподъёмность");
        }
        for (double p : new double[] {-0.1, 1.1, Double.NaN, Double.POSITIVE_INFINITY})
            badArgument(() -> new Elevator(1000, p), "неверная вероятность");
        badArgument(() -> e.call(0), "нулевой этаж");
        badArgument(() -> e.call(11), "этаж выше здания");
        badArgument(() -> new Elevator(1000, 0, 0, 1), "неверное число этажей");
        check(e.getCargo() == 0 && e.getFloor() == 1, "ошибки не меняют данные");
        Elevator x = new Elevator(1000, 0.5, 10, 18), y = new Elevator(1000, 0.5, 10, 18);
        x.call(10); y.call(10); boolean same = true;
        for (int i = 0; i < 30; i++) {
            x.advance(); y.advance();
            same = same && x.getFloor() == y.getFloor() && x.getState().equals(y.getState());
            x.restorePower(); y.restorePower();
        }
        check(same, "воспроизводимость вероятностной модели");
        check(x.getFloor() == 10 && x.getState().equals("Покой"), "прибытие после восстановления");
    }

    static int checks;
    static void check(boolean value, String name) {
        if (!value) throw new AssertionError(name);
        checks++;
        System.out.println("PASS: " + name);
    }
    static void near(double expected, double actual, String name) {
        check(Double.isFinite(actual) && Math.abs(expected - actual)
                <= 1e-8 * Math.max(1, Math.abs(expected)), name);
    }
    static void badArgument(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalArgumentException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонён аргумент: " + name);
    }
    static void badState(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalStateException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонена операция: " + name);
    }
    static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }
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
