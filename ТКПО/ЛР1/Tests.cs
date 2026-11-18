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
        HospitalService h = new HospitalService();
        Doctor author = new Doctor("Лечащий врач"), other = new Doctor("Другой врач");
        Nurse nurse = new Nurse("Медсестра");
        Patient p = new Patient("Пациент");
        Check(!p.IsDischarged() && p.GetDoctor() == null, "начальное состояние пациента");
        BadArgument(() => new Patient(" "), "пустое имя пациента");
        BadArgument(() => new Doctor(null), "нет имени врача");
        BadArgument(() => new Nurse(""), "пустое имя медсестры");
        BadArgument(() => h.AssignDoctor(null, author), "нет пациента");
        BadArgument(() => h.AssignDoctor(p, null), "нет врача");
        BadState(() => h.Prescribe(author, p, new Operation("Операция")), "не назначен лечащий врач");
        h.AssignDoctor(p, author);
        Check(p.GetDoctor() == author, "назначение лечащего врача");
        BadState(() => h.Prescribe(other, p, new Procedure("Процедура", 10)), "чужой врач назначает лечение");
        BadArgument(() => new Procedure("П", 0), "нулевая длительность");
        BadArgument(() => new Medicine("Препарат", ""), "пустая дозировка");
        BadArgument(() => new Operation(""), "пустое название операции");
        BadArgument(() => h.Prescribe(author, p, null), "нет лечения");
        Prescription a = h.Prescribe(author, p, new Procedure("Перевязка", 15));
        Prescription b = h.Prescribe(author, p, new Medicine("Препарат", "1 таблетка"));
        Prescription c = h.Prescribe(author, p, new Operation("Операция"));
        Check(p.GetPrescriptions().Count == 3, "три вида назначений");
        Check(a.GetTreatment().Describe().Contains("15"), "описание процедуры");
        Check(b.GetTreatment().Describe().Contains("1 таблетка"), "описание лекарства");
        Check(c.GetTreatment().Describe().Contains("Операция"), "описание операции");
        p.GetPrescriptions().Clear();
        Check(p.GetPrescriptions().Count == 3, "список назначений выдаётся копией");
        BadState(() => h.Execute(author, a), "врач не выполняет собственное назначение");
        Check(!a.IsCompleted(), "отказ не меняет назначение");
        BadArgument(() => h.Execute(null, a), "нет исполнителя");
        BadArgument(() => h.Execute(nurse, null), "нет назначения");
        BadState(() => h.Discharge(p, DischargeReason.TREATMENT_COMPLETED), "лечение не завершено");
        h.Execute(nurse, a); h.Execute(nurse, b); h.Execute(other, c);
        Check(a.GetPerformer() == nurse && c.GetPerformer() == other, "медсестра и другой врач выполняют назначения");
        BadState(() => h.Execute(other, a), "повторное выполнение");
        Treatment diet = new Diet();
        Prescription extension = h.Prescribe(author, p, diet);
        h.Execute(nurse, extension);
        Check(extension.IsCompleted() && extension.GetTreatment() == diet, "OCP: новый вид лечения без изменения сервиса");
        h.Discharge(p, DischargeReason.TREATMENT_COMPLETED);
        Check(p.IsDischarged() && p.GetDischargeReason() == DischargeReason.TREATMENT_COMPLETED, "выписка по завершении лечения");
        BadState(() => h.Prescribe(author, p, diet), "назначение после выписки");
        BadState(() => h.AssignDoctor(p, other), "смена врача после выписки");
        BadState(() => h.Discharge(p, DischargeReason.OTHER), "повторная выписка");
        Patient empty = new Patient("Без назначений");
        BadState(() => h.Discharge(empty, DischargeReason.TREATMENT_COMPLETED), "нет завершённого лечения");
        BadArgument(() => h.Discharge(empty, null), "нет причины выписки");
        foreach (DischargeReason reason in new DischargeReason[] {DischargeReason.RULE_VIOLATION, DischargeReason.OTHER}) {
            Patient next = new Patient("Другой пациент"); h.AssignDoctor(next, author);
            Prescription pending = h.Prescribe(author, next, diet);
            h.Discharge(next, reason);
            Check(next.GetDischargeReason() == reason, "особая причина выписки: " + reason);
            BadState(() => h.Execute(nurse, pending), "выполнение после выписки");
        }
        Patient sameName = new Patient(p.GetName());
        Check(!sameName.GetId().Equals(p.GetId()), "тёзки имеют разные идентификаторы");
        h.AssignDoctor(sameName, author); h.AssignDoctor(sameName, other);
        Check(sameName.GetDoctor() == other, "смена лечащего врача во время лечения");
    }

    private static int checks;
    private static void Check(bool value, string name) {
        if (!value) throw new Exception(name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }
    private static void BadArgument(Action action, string name) {
        try { action.Invoke(); }
        catch (ArgumentException) { Check(true, name); return; }
        throw new Exception("Не отклонён аргумент: " + name);
    }
    private static void BadState(Action action, string name) {
        try { action.Invoke(); }
        catch (InvalidOperationException) { Check(true, name); return; }
        throw new Exception("Не отклонена операция: " + name);
    }
    private static void Summary() {
        Console.WriteLine("Проверок: " + checks + ". Ошибок: 0.");
    }
}

class Diet : Treatment { public string Describe() { return "Диета: стол 5"; } }
