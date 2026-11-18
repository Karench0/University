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
        HospitalService hospital = new HospitalService();
        Doctor anna = new Doctor("Иванова Анна");
        Doctor oleg = new Doctor("Петров Олег");
        Nurse nurse = new Nurse("Смирнова Елена");
        Patient karen = new Patient("Мкртчян Карен");
        hospital.AssignDoctor(karen, anna);
        Prescription procedure = hospital.Prescribe(anna, karen, new Procedure("Перевязка", 15));
        Prescription medicine = hospital.Prescribe(anna, karen, new Medicine("Препарат А", "1 таблетка"));
        Prescription operation = hospital.Prescribe(anna, karen, new Operation("Учебная операция"));
        foreach (Prescription p in karen.GetPrescriptions())
            Console.WriteLine("Назначено: " + p.GetTreatment().Describe());
        hospital.Execute(nurse, procedure);
        hospital.Execute(nurse, medicine);
        hospital.Execute(oleg, operation);
        foreach (Prescription p in karen.GetPrescriptions()) Console.WriteLine(p);
        hospital.Discharge(karen, DischargeReason.TREATMENT_COMPLETED);
        Console.WriteLine(karen);
        Patient second = new Patient("Соколов Игорь");
        hospital.AssignDoctor(second, oleg);
        hospital.Discharge(second, DischargeReason.RULE_VIOLATION);
        Console.WriteLine(second);
        Patient third = new Patient("Орлова Мария");
        hospital.AssignDoctor(third, anna);
        hospital.Discharge(third, DischargeReason.OTHER);
        Console.WriteLine(third);
    }
}

class Names {
    public static string Require(string value) {
        if (value == null || string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Пустое имя или название.");
        return value;
    }
}

interface MedicalWorker {
    public string GetName();
    public bool CanExecute(Doctor author);
}

class Doctor : MedicalWorker {
    private readonly string name;
    public Doctor(string name) { this.name = Names.Require(name); }
    public string GetName() { return name; }
    public bool CanExecute(Doctor author) { return this != author; }
}

class Nurse : MedicalWorker {
    private readonly string name;
    public Nurse(string name) { this.name = Names.Require(name); }
    public string GetName() { return name; }
    public bool CanExecute(Doctor author) { return true; }
}

// OCP: новый вид лечения реализует Treatment; HospitalService менять не нужно.
interface Treatment {
    public string Describe();
}

class Procedure : Treatment {
    private readonly string name;
    private readonly int minutes;
    public Procedure(string name, int minutes) {
        this.name = Names.Require(name);
        if (minutes <= 0) throw new ArgumentException("Длительность должна быть положительной.");
        this.minutes = minutes;
    }
    public string Describe() { return "Процедура: " + name + ", " + minutes + " мин."; }
}

class Medicine : Treatment {
    private readonly string name, dose;
    public Medicine(string name, string dose) {
        this.name = Names.Require(name); this.dose = Names.Require(dose);
    }
    public string Describe() { return "Лекарство: " + name + ", " + dose; }
}

class Operation : Treatment {
    private readonly string name;
    public Operation(string name) { this.name = Names.Require(name); }
    public string Describe() { return "Операция: " + name; }
}

enum DischargeReason { TREATMENT_COMPLETED, RULE_VIOLATION, OTHER }

// SRP: Patient отвечает за данные пациента и его состояние.
class Patient {
    private readonly Guid id = Guid.NewGuid();
    private readonly string name;
    private Doctor doctor;
    private readonly List<Prescription> prescriptions = new List<Prescription>();
    private DischargeReason? dischargeReason;
    public Patient(string name) { this.name = Names.Require(name); }
    public Guid GetId() { return id; }
    public string GetName() { return name; }
    public Doctor GetDoctor() { return doctor; }
    public bool IsDischarged() { return dischargeReason != null; }
    public DischargeReason? GetDischargeReason() { return dischargeReason; }
    public List<Prescription> GetPrescriptions() { return new List<Prescription>(prescriptions); }
    public void RequireActive() {
        if (IsDischarged()) throw new InvalidOperationException("Пациент уже выписан.");
    }
    public void AssignDoctor(Doctor doctor) {
        RequireActive();
        if (doctor == null) throw new ArgumentException("Нет врача.");
        this.doctor = doctor;
    }
    public void AddPrescription(Prescription prescription) {
        RequireActive();
        if (prescription == null || prescription.GetPatient() != this)
            throw new ArgumentException("Назначение другого пациента.");
        if (prescriptions.Contains(prescription)) throw new InvalidOperationException("Назначение уже добавлено.");
        prescriptions.Add(prescription);
    }
    public void Discharge(DischargeReason? reason) {
        RequireActive();
        if (reason == null) throw new ArgumentException("Нет причины выписки.");
        if (reason == DischargeReason.TREATMENT_COMPLETED) {
            if (prescriptions.Count == 0) throw new InvalidOperationException("Лечение ещё не назначено.");
            foreach (Prescription p in prescriptions)
                if (!p.IsCompleted()) throw new InvalidOperationException("Лечение ещё не завершено.");
        }
        dischargeReason = reason;
    }
    public override string ToString() {
        return name + ": " + (IsDischarged() ? "выписан, причина " + dischargeReason : "на лечении");
    }
}

// SRP: Prescription отвечает за одно назначение и правила его выполнения.
class Prescription {
    private readonly Patient patient;
    private readonly Doctor author;
    private readonly Treatment treatment;
    private MedicalWorker performer;
    public Prescription(Patient patient, Doctor author, Treatment treatment) {
        if (patient == null || author == null || treatment == null)
            throw new ArgumentException("Не заданы данные назначения.");
        patient.RequireActive();
        if (patient.GetDoctor() != author) throw new InvalidOperationException("Назначает только лечащий врач.");
        this.patient = patient; this.author = author; this.treatment = treatment;
    }
    public Patient GetPatient() { return patient; }
    public Treatment GetTreatment() { return treatment; }
    public MedicalWorker GetPerformer() { return performer; }
    public bool IsCompleted() { return performer != null; }
    public void Execute(MedicalWorker worker) {
        if (worker == null) throw new ArgumentException("Нет исполнителя.");
        patient.RequireActive();
        if (IsCompleted()) throw new InvalidOperationException("Назначение уже выполнено.");
        if (!worker.CanExecute(author)) throw new InvalidOperationException("Нужна медсестра или другой врач.");
        performer = worker;
    }
    public override string ToString() {
        return patient.GetName() + " | " + treatment.Describe() + " | назначил " + author.GetName()
                + " | " + (IsCompleted() ? "выполнил " + performer.GetName() : "ожидает выполнения");
    }
}

// SRP: сервис связывает действия; вывод и тесты вынесены из него.
// OCP: Prescribe принимает Treatment, а не конкретный Procedure/Medicine/Operation.
class HospitalService {
    public void AssignDoctor(Patient patient, Doctor doctor) {
        RequirePatient(patient); patient.AssignDoctor(doctor);
    }
    public Prescription Prescribe(Doctor doctor, Patient patient, Treatment treatment) {
        Prescription p = new Prescription(patient, doctor, treatment);
        patient.AddPrescription(p);
        return p;
    }
    public void Execute(MedicalWorker worker, Prescription prescription) {
        if (prescription == null) throw new ArgumentException("Нет назначения.");
        prescription.Execute(worker);
    }
    public void Discharge(Patient patient, DischargeReason? reason) {
        RequirePatient(patient); patient.Discharge(reason);
    }
    private void RequirePatient(Patient patient) {
        if (patient == null) throw new ArgumentException("Нет пациента.");
    }
}
