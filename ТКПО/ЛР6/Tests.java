import java.io.*;
import java.nio.charset.StandardCharsets;
import java.util.*;

public class Tests {
    public static void main(String[] args) {
        tests();
        summary();
    }

    private static void tests() {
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

    private static int checks;
    private static void check(boolean value, String name) {
        if (!value) throw new AssertionError(name);
        checks++;
        System.out.println("PASS: " + name);
    }
    private static void near(double expected, double actual, String name) {
        check(Double.isFinite(actual) && Math.abs(expected - actual)
                <= 1e-8 * Math.max(1, Math.abs(expected)), name);
    }
    private static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static class CounterObserver implements Observer {
        int count;
        public void update() { count++; }
    }
}
