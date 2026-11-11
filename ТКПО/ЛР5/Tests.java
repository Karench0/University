import java.util.*;

public class Tests {
    public static void main(String[] args) {
        tests();
        summary();
    }

    private static void tests() {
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
    private static void badArgument(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalArgumentException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонён аргумент: " + name);
    }
    private static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }
}
