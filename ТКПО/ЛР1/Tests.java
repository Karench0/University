import java.util.*;

public class Tests {
    public static void main(String[] args) {
        tests();
        summary();
    }

    private static void tests() {
        HospitalService h = new HospitalService();
        Doctor author = new Doctor("Лечащий врач"), other = new Doctor("Другой врач");
        Nurse nurse = new Nurse("Медсестра");
        Patient p = new Patient("Пациент");
        check(!p.isDischarged() && p.getDoctor() == null, "начальное состояние пациента");
        badArgument(() -> new Patient(" "), "пустое имя пациента");
        badArgument(() -> new Doctor(null), "нет имени врача");
        badArgument(() -> new Nurse(""), "пустое имя медсестры");
        badArgument(() -> h.assignDoctor(null, author), "нет пациента");
        badArgument(() -> h.assignDoctor(p, null), "нет врача");
        badState(() -> h.prescribe(author, p, new Operation("Операция")), "не назначен лечащий врач");
        h.assignDoctor(p, author);
        check(p.getDoctor() == author, "назначение лечащего врача");
        badState(() -> h.prescribe(other, p, new Procedure("Процедура", 10)), "чужой врач назначает лечение");
        badArgument(() -> new Procedure("П", 0), "нулевая длительность");
        badArgument(() -> new Medicine("Препарат", ""), "пустая дозировка");
        badArgument(() -> new Operation(""), "пустое название операции");
        badArgument(() -> h.prescribe(author, p, null), "нет лечения");
        Prescription a = h.prescribe(author, p, new Procedure("Перевязка", 15));
        Prescription b = h.prescribe(author, p, new Medicine("Препарат", "1 таблетка"));
        Prescription c = h.prescribe(author, p, new Operation("Операция"));
        check(p.getPrescriptions().size() == 3, "три вида назначений");
        check(a.getTreatment().describe().contains("15"), "описание процедуры");
        check(b.getTreatment().describe().contains("1 таблетка"), "описание лекарства");
        check(c.getTreatment().describe().contains("Операция"), "описание операции");
        p.getPrescriptions().clear();
        check(p.getPrescriptions().size() == 3, "список назначений выдаётся копией");
        badState(() -> h.execute(author, a), "врач не выполняет собственное назначение");
        check(!a.isCompleted(), "отказ не меняет назначение");
        badArgument(() -> h.execute(null, a), "нет исполнителя");
        badArgument(() -> h.execute(nurse, null), "нет назначения");
        badState(() -> h.discharge(p, DischargeReason.TREATMENT_COMPLETED), "лечение не завершено");
        h.execute(nurse, a); h.execute(nurse, b); h.execute(other, c);
        check(a.getPerformer() == nurse && c.getPerformer() == other, "медсестра и другой врач выполняют назначения");
        badState(() -> h.execute(other, a), "повторное выполнение");
        Treatment diet = () -> "Диета: стол 5";
        Prescription extension = h.prescribe(author, p, diet);
        h.execute(nurse, extension);
        check(extension.isCompleted() && extension.getTreatment() == diet, "OCP: новый вид лечения без изменения сервиса");
        h.discharge(p, DischargeReason.TREATMENT_COMPLETED);
        check(p.isDischarged() && p.getDischargeReason() == DischargeReason.TREATMENT_COMPLETED, "выписка по завершении лечения");
        badState(() -> h.prescribe(author, p, diet), "назначение после выписки");
        badState(() -> h.assignDoctor(p, other), "смена врача после выписки");
        badState(() -> h.discharge(p, DischargeReason.OTHER), "повторная выписка");
        Patient empty = new Patient("Без назначений");
        badState(() -> h.discharge(empty, DischargeReason.TREATMENT_COMPLETED), "нет завершённого лечения");
        badArgument(() -> h.discharge(empty, null), "нет причины выписки");
        for (DischargeReason reason : new DischargeReason[] {DischargeReason.RULE_VIOLATION, DischargeReason.OTHER}) {
            Patient next = new Patient("Другой пациент"); h.assignDoctor(next, author);
            Prescription pending = h.prescribe(author, next, diet);
            h.discharge(next, reason);
            check(next.getDischargeReason() == reason, "особая причина выписки: " + reason);
            badState(() -> h.execute(nurse, pending), "выполнение после выписки");
        }
        Patient sameName = new Patient(p.getName());
        check(!sameName.getId().equals(p.getId()), "тёзки имеют разные идентификаторы");
        h.assignDoctor(sameName, author); h.assignDoctor(sameName, other);
        check(sameName.getDoctor() == other, "смена лечащего врача во время лечения");
    }

    private static int checks;
    private static void check(boolean value, String name) {
        if (!value) throw new AssertionError(name);
        checks++;
        System.out.println("PASS: " + name);
    }
    private static void badArgument(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalArgumentException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонён аргумент: " + name);
    }
    private static void badState(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalStateException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонена операция: " + name);
    }
    private static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }
}
