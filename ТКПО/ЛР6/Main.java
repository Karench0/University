import java.io.*;
import java.nio.charset.StandardCharsets;
import java.util.*;

public class Main {
    public static void main(String[] args) {
        List<String> flags = Arrays.asList(args);
        if (flags.contains("--test")) { tests(); summary(); return; }
        ElevatorModel model = new ElevatorModel(flags.contains("--blackout") ? 1 : 0);
        CompactView compact = new CompactView(model, System.out);
        DetailView detail = new DetailView(model, System.out);
        ElevatorController controller = new ElevatorController(model);
        compact.update(); detail.update();
        if (flags.contains("--demo")) {
            for (String command : new String[] {"load 500", "call 3", "step", "step",
                    "unload 500", "load 1001", "call 2", "unload 1001", "call 4", "load 1", "power"}) {
                System.out.println("> " + command);
                System.out.println(controller.execute(command));
            }
        } else {
            System.out.println("Команды: call этаж, load кг, unload кг, step, power, exit");
            Scanner input = new Scanner(System.in);
            while (input.hasNextLine()) {
                String command = input.nextLine().trim();
                if (command.equals("exit")) break;
                System.out.println(controller.execute(command));
            }
        }
        model.removeObserver(compact); model.removeObserver(detail);
    }
    static void tests() {
        ElevatorModel model = new ElevatorModel(0);
        ElevatorController controller = new ElevatorController(model);
        ByteArrayOutputStream first = new ByteArrayOutputStream();
        ByteArrayOutputStream second = new ByteArrayOutputStream();
        CompactView compact = new CompactView(model, new PrintStream(first, true, StandardCharsets.UTF_8));
        new DetailView(model, new PrintStream(second, true, StandardCharsets.UTF_8));
        CounterObserver count = new CounterObserver();
        model.addObserver(count); model.addObserver(count);
        controller.execute("load 500");
        check(model.getCargo() == 500 && count.count == 1, "команда меняет модель, один сигнал");
        check(first.toString(StandardCharsets.UTF_8).contains("500"), "первый View обновился");
        check(second.toString(StandardCharsets.UTF_8).contains("500.0/1000.0"), "второй View обновился");
        controller.execute("call 3"); controller.execute("step"); controller.execute("step");
        check(model.getFloor() == 3 && model.getState().equals("Покой"), "движение через Controller");
        controller.execute("unload 500"); controller.execute("load 1001");
        check(model.getState().equals("Перегружен"), "State сохранён в MVC");
        controller.execute("unload 1001"); near(0, model.getCargo(), "снятие перегрузки");
        int before = count.count;
        for (String command : new String[] {"call 0", "load -1", "load NaN", "load Infinity",
                "load abc", "step extra", "???", ""}) controller.execute(command);
        check(count.count == before && model.getCargo() == 0, "ошибочные команды не меняют модель");
        controller.execute("load 0,5"); near(0.5, model.getCargo(), "десятичная запятая");
        String oldFirst = first.toString(StandardCharsets.UTF_8);
        model.removeObserver(compact); controller.execute("unload 0.5");
        check(first.toString(StandardCharsets.UTF_8).equals(oldFirst), "отписка первого View");
        check(second.toString(StandardCharsets.UTF_8).contains("0.0/1000.0"), "второй View работает");
        before = count.count; model.load(1);
        check(count.count == before + 1, "прямое изменение Model уведомляет View");
        ElevatorModel b = new ElevatorModel(1); ElevatorController bc = new ElevatorController(b);
        bc.execute("call 2"); bc.execute("step");
        check(b.getState().equals("Нет питания"), "MVC отключение");
        bc.execute("power"); check(b.getState().equals("Движение"), "MVC восстановление");
        bc.execute("load 1"); check(b.getState().equals("Авария"), "MVC авария");
        bc.execute("power"); check(b.getState().equals("Авария"), "авария не ремонтируется питанием");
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

interface Observer { void update(); }

class Observable {
    private final List<Observer> observers = new ArrayList<>();
    void addObserver(Observer observer) {
        Objects.requireNonNull(observer);
        if (!observers.contains(observer)) observers.add(observer);
    }
    void removeObserver(Observer observer) { observers.remove(observer); }
    protected void notifyObservers() {
        for (Observer observer : new ArrayList<>(observers)) observer.update();
    }
}

class ElevatorModel extends Observable {
    private final Elevator elevator;
    ElevatorModel(double probability) { elevator = new Elevator(1000, probability); }
    int getFloor() { return elevator.getFloor(); }
    int getTarget() { return elevator.getTarget(); }
    double getCargo() { return elevator.getCargo(); }
    double getCapacity() { return elevator.getCapacity(); }
    String getState() { return elevator.getState(); }
    String getMessage() { return elevator.getMessage(); }
    // После обработки команды модель сама уведомляет все представления.
    void call(int floor) { elevator.call(floor); notifyObservers(); }
    void load(double mass) { elevator.load(mass); notifyObservers(); }
    void unload(double mass) { elevator.unload(mass); notifyObservers(); }
    void restorePower() { elevator.restorePower(); notifyObservers(); }
    void advance() { elevator.advance(); notifyObservers(); }
}

class CompactView implements Observer {
    private final ElevatorModel model;
    private final PrintStream output;
    CompactView(ElevatorModel model, PrintStream output) {
        this.model = model; this.output = output; model.addObserver(this);
    }
    public void update() {
        output.println("[Кратко] " + model.getState() + "; этаж " + model.getFloor()
                + "; груз " + model.getCargo() + " кг");
    }
}

class DetailView implements Observer {
    private final ElevatorModel model;
    private final PrintStream output;
    DetailView(ElevatorModel model, PrintStream output) {
        this.model = model; this.output = output; model.addObserver(this);
    }
    public void update() {
        output.println("[Подробно] " + model.getFloor() + " -> " + model.getTarget()
                + "; " + model.getCargo() + "/" + model.getCapacity() + " кг; " + model.getState());
        output.println("Сообщение: " + model.getMessage());
    }
}

class ElevatorController {
    private final ElevatorModel model;
    ElevatorController(ElevatorModel model) { this.model = model; }
    String execute(String command) {
        String[] p = command.trim().split("\\s+");
        try {
            if (p.length == 2 && p[0].equals("call")) model.call(Integer.parseInt(p[1]));
            else if (p.length == 2 && p[0].equals("load"))
                model.load(Double.parseDouble(p[1].replace(',', '.')));
            else if (p.length == 2 && p[0].equals("unload"))
                model.unload(Double.parseDouble(p[1].replace(',', '.')));
            else if (p.length == 1 && p[0].equals("step")) model.advance();
            else if (p.length == 1 && p[0].equals("power")) model.restorePower();
            else return "Команды: call этаж, load кг, unload кг, step, power, exit";
            return "Команда обработана.";
        } catch (IllegalArgumentException ex) { return "Неверное значение: " + ex.getMessage(); }
    }
}

class CounterObserver implements Observer {
    int count;
    public void update() { count++; }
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
