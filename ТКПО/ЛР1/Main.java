import java.util.*;

public class Main {
    public static void main(String[] args) {
        HospitalService hospital = new HospitalService();
        Doctor anna = new Doctor("Иванова Анна");
        Doctor oleg = new Doctor("Петров Олег");
        Nurse nurse = new Nurse("Смирнова Елена");
        Patient karen = new Patient("Мкртчян Карен");
        hospital.assignDoctor(karen, anna);
        Prescription procedure = hospital.prescribe(anna, karen, new Procedure("Перевязка", 15));
        Prescription medicine = hospital.prescribe(anna, karen, new Medicine("Препарат А", "1 таблетка"));
        Prescription operation = hospital.prescribe(anna, karen, new Operation("Учебная операция"));
        for (Prescription p : karen.getPrescriptions())
            System.out.println("Назначено: " + p.getTreatment().describe());
        hospital.execute(nurse, procedure);
        hospital.execute(nurse, medicine);
        hospital.execute(oleg, operation);
        for (Prescription p : karen.getPrescriptions()) System.out.println(p);
        hospital.discharge(karen, DischargeReason.TREATMENT_COMPLETED);
        System.out.println(karen);
        Patient second = new Patient("Соколов Игорь");
        hospital.assignDoctor(second, oleg);
        hospital.discharge(second, DischargeReason.RULE_VIOLATION);
        System.out.println(second);
        Patient third = new Patient("Орлова Мария");
        hospital.assignDoctor(third, anna);
        hospital.discharge(third, DischargeReason.OTHER);
        System.out.println(third);
    }
}

class Names {
    static String require(String value) {
        if (value == null || value.isBlank()) throw new IllegalArgumentException("Пустое имя или название.");
        return value;
    }
}

interface MedicalWorker {
    String getName();
    boolean canExecute(Doctor author);
}

class Doctor implements MedicalWorker {
    private final String name;
    Doctor(String name) { this.name = Names.require(name); }
    public String getName() { return name; }
    public boolean canExecute(Doctor author) { return this != author; }
}

class Nurse implements MedicalWorker {
    private final String name;
    Nurse(String name) { this.name = Names.require(name); }
    public String getName() { return name; }
    public boolean canExecute(Doctor author) { return true; }
}

interface Treatment {
    String describe();
}

class Procedure implements Treatment {
    private final String name;
    private final int minutes;
    Procedure(String name, int minutes) {
        this.name = Names.require(name);
        if (minutes <= 0) throw new IllegalArgumentException("Длительность должна быть положительной.");
        this.minutes = minutes;
    }
    public String describe() { return "Процедура: " + name + ", " + minutes + " мин."; }
}

class Medicine implements Treatment {
    private final String name, dose;
    Medicine(String name, String dose) {
        this.name = Names.require(name); this.dose = Names.require(dose);
    }
    public String describe() { return "Лекарство: " + name + ", " + dose; }
}

class Operation implements Treatment {
    private final String name;
    Operation(String name) { this.name = Names.require(name); }
    public String describe() { return "Операция: " + name; }
}

enum DischargeReason { TREATMENT_COMPLETED, RULE_VIOLATION, OTHER }

class Patient {
    private final UUID id = UUID.randomUUID();
    private final String name;
    private Doctor doctor;
    private final List<Prescription> prescriptions = new ArrayList<>();
    private DischargeReason dischargeReason;
    Patient(String name) { this.name = Names.require(name); }
    UUID getId() { return id; }
    String getName() { return name; }
    Doctor getDoctor() { return doctor; }
    boolean isDischarged() { return dischargeReason != null; }
    DischargeReason getDischargeReason() { return dischargeReason; }
    List<Prescription> getPrescriptions() { return new ArrayList<>(prescriptions); }
    void requireActive() {
        if (isDischarged()) throw new IllegalStateException("Пациент уже выписан.");
    }
    void assignDoctor(Doctor doctor) {
        requireActive();
        if (doctor == null) throw new IllegalArgumentException("Нет врача.");
        this.doctor = doctor;
    }
    void addPrescription(Prescription prescription) {
        requireActive();
        if (prescription == null || prescription.getPatient() != this)
            throw new IllegalArgumentException("Назначение другого пациента.");
        if (prescriptions.contains(prescription)) throw new IllegalStateException("Назначение уже добавлено.");
        prescriptions.add(prescription);
    }
    void discharge(DischargeReason reason) {
        requireActive();
        if (reason == null) throw new IllegalArgumentException("Нет причины выписки.");
        if (reason == DischargeReason.TREATMENT_COMPLETED) {
            if (prescriptions.isEmpty()) throw new IllegalStateException("Лечение ещё не назначено.");
            for (Prescription p : prescriptions)
                if (!p.isCompleted()) throw new IllegalStateException("Лечение ещё не завершено.");
        }
        dischargeReason = reason;
    }
    public String toString() {
        return name + ": " + (isDischarged() ? "выписан, причина " + dischargeReason : "на лечении");
    }
}

class Prescription {
    private final Patient patient;
    private final Doctor author;
    private final Treatment treatment;
    private MedicalWorker performer;
    Prescription(Patient patient, Doctor author, Treatment treatment) {
        if (patient == null || author == null || treatment == null)
            throw new IllegalArgumentException("Не заданы данные назначения.");
        patient.requireActive();
        if (patient.getDoctor() != author) throw new IllegalStateException("Назначает только лечащий врач.");
        this.patient = patient; this.author = author; this.treatment = treatment;
    }
    Patient getPatient() { return patient; }
    Treatment getTreatment() { return treatment; }
    MedicalWorker getPerformer() { return performer; }
    boolean isCompleted() { return performer != null; }
    void execute(MedicalWorker worker) {
        if (worker == null) throw new IllegalArgumentException("Нет исполнителя.");
        patient.requireActive();
        if (isCompleted()) throw new IllegalStateException("Назначение уже выполнено.");
        if (!worker.canExecute(author)) throw new IllegalStateException("Нужна медсестра или другой врач.");
        performer = worker;
    }
    public String toString() {
        return patient.getName() + " | " + treatment.describe() + " | назначил " + author.getName()
                + " | " + (isCompleted() ? "выполнил " + performer.getName() : "ожидает выполнения");
    }
}

class HospitalService {
    void assignDoctor(Patient patient, Doctor doctor) {
        requirePatient(patient); patient.assignDoctor(doctor);
    }
    Prescription prescribe(Doctor doctor, Patient patient, Treatment treatment) {
        Prescription p = new Prescription(patient, doctor, treatment);
        patient.addPrescription(p);
        return p;
    }
    void execute(MedicalWorker worker, Prescription prescription) {
        if (prescription == null) throw new IllegalArgumentException("Нет назначения.");
        prescription.execute(worker);
    }
    void discharge(Patient patient, DischargeReason reason) {
        requirePatient(patient); patient.discharge(reason);
    }
    private void requirePatient(Patient patient) {
        if (patient == null) throw new IllegalArgumentException("Нет пациента.");
    }
}
