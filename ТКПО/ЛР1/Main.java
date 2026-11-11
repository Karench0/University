import java.util.*;

public class Main {
    public static void main(String[] args) {
        if (args.length > 0 && args[0].equals("--test")) {
            tests(); summary(); return;
        }
        Teacher anna = new Teacher("Иванова Анна");
        Teacher oleg = new Teacher("Петров Олег");
        Student karen = new Student("Мкртчян Карен");
        Student maria = new Student("Соколова Мария");
        Course java = new Course("Основы Java", anna);
        Course algorithms = new Course("Алгоритмы", oleg);
        java.openEnrollment(anna);
        java.enroll(karen); java.enroll(maria);
        algorithms.openEnrollment(oleg); algorithms.enroll(maria);
        java.start(anna); algorithms.start(oleg);
        java.complete(anna); algorithms.complete(oleg);
        GradeArchive archive = new MemoryGradeArchive();
        GradingService service = new GradingService(archive);
        service.assign(anna, java, karen, 5);
        service.assign(anna, java, maria, 4);
        service.assign(oleg, algorithms, maria, 5);
        for (Grade grade : archive.readAll()) System.out.println(grade);
        System.out.println("Архив содержит " + archive.readAll().size() + " оценки.");
    }

    static void tests() {
        Teacher t = new Teacher("Преподаватель");
        Teacher other = new Teacher("Другой");
        Student s = new Student("Студент");
        Course c = new Course("Курс", t);
        check(c.getState() == CourseStage.DRAFT, "начальный этап");
        badArgument(() -> new Student(" "), "пустое имя студента");
        badArgument(() -> new Teacher(""), "пустое имя преподавателя");
        badArgument(() -> new Course("", t), "пустое название курса");
        badArgument(() -> new Course("Курс", null), "нет преподавателя");
        badState(() -> c.enroll(s), "запись до открытия");
        badState(() -> c.openEnrollment(other), "чужой преподаватель");
        c.openEnrollment(t);
        badState(() -> c.start(t), "курс без студентов");
        c.enroll(s);
        badState(() -> c.enroll(s), "повторная запись");
        c.enroll(new Student("Студент"));
        check(c.getStudentCount() == 2, "тёзки являются разными людьми");
        GradeArchive a = new MemoryGradeArchive();
        GradingService service = new GradingService(a);
        badState(() -> service.assign(t, c, s, 5), "оценка до завершения");
        c.start(t);
        badState(() -> c.enroll(new Student("Поздний")), "запись после начала");
        badState(() -> c.complete(other), "чужой преподаватель завершает курс");
        c.complete(t);
        badState(() -> service.assign(other, c, s, 5), "чужой преподаватель оценивает");
        badState(() -> service.assign(t, c, new Student("Другой"), 5), "студент не записан");
        badArgument(() -> service.assign(t, c, s, 1), "оценка ниже 2");
        badArgument(() -> service.assign(t, c, s, 6), "оценка выше 5");
        service.assign(t, c, s, 2);
        check(a.readAll().get(0).value == 2, "нижняя граница оценки");
        badState(() -> service.assign(t, c, s, 5), "оценка уже есть");
        List<Grade> snapshot = a.readAll(); snapshot.clear();
        check(a.readAll().size() == 1, "архив выдаёт копию списка");
        Student second = new Student("Второй");
        Course next = new Course("Другой курс", t);
        next.openEnrollment(t); next.enroll(second); next.enroll(s);
        next.start(t); next.complete(t);
        service.assign(t, next, s, 5);
        service.assign(t, next, second, 4);
        check(a.readAll().size() == 3, "несколько курсов и студентов");
        GradeArchive logged = new LoggedGradeArchive();
        new GradingService(logged).assign(t, next, second, 5);
        check(logged.readAll().size() == 1, "новый архив без изменения сервиса OCP");
        badState(() -> c.start(t), "повторный запуск завершённого курса");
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

class Student {
    private final UUID id = UUID.randomUUID();
    private final String name;
    Student(String name) { this.name = Names.require(name); }
    UUID getId() { return id; }
    String getName() { return name; }
}

class Teacher {
    private final String name;
    Teacher(String name) { this.name = Names.require(name); }
    String getName() { return name; }
}

class Names {
    static String require(String value) {
        if (value == null || value.isBlank())
            throw new IllegalArgumentException("Пустая строка.");
        return value;
    }
}

enum CourseStage { DRAFT, ENROLLMENT_OPEN, IN_PROGRESS, COMPLETED }

class Course {
    private final UUID id = UUID.randomUUID();
    private final String title;
    private final Teacher teacher;
    private final Set<Student> students = new HashSet<>();
    private CourseStage state = CourseStage.DRAFT;
    Course(String title, Teacher teacher) {
        this.title = Names.require(title);
        if (teacher == null) throw new IllegalArgumentException("Нет преподавателя.");
        this.teacher = teacher;
    }
    UUID getId() { return id; }
    String getTitle() { return title; }
    Teacher getTeacher() { return teacher; }
    CourseStage getState() { return state; }
    int getStudentCount() { return students.size(); }
    boolean hasStudent(Student student) { return students.contains(student); }
    void requireTeacher(Teacher actor) {
        if (actor != teacher) throw new IllegalStateException("Это чужой курс.");
    }
    // Менять этап курса может только его преподаватель.
    private void changeStage(Teacher actor, CourseStage expected, CourseStage next) {
        requireTeacher(actor);
        if (state != expected) throw new IllegalStateException("Неверный этап.");
        state = next;
    }
    void openEnrollment(Teacher actor) {
        changeStage(actor, CourseStage.DRAFT, CourseStage.ENROLLMENT_OPEN);
    }
    void enroll(Student student) {
        if (student == null) throw new IllegalArgumentException("Нет студента.");
        if (state != CourseStage.ENROLLMENT_OPEN)
            throw new IllegalStateException("Запись закрыта.");
        if (!students.add(student)) throw new IllegalStateException("Уже записан.");
    }
    void start(Teacher actor) {
        if (students.isEmpty()) throw new IllegalStateException("Нет студентов.");
        changeStage(actor, CourseStage.ENROLLMENT_OPEN, CourseStage.IN_PROGRESS);
    }
    void complete(Teacher actor) {
        changeStage(actor, CourseStage.IN_PROGRESS, CourseStage.COMPLETED);
    }
}

// Оценка хранит снимок данных курса и студента.
class Grade {
    final UUID studentId, courseId;
    final String studentName, courseTitle, teacherName;
    final int value;
    Grade(Student student, Course course, int value) {
        this.studentId = student.getId(); this.courseId = course.getId();
        this.studentName = student.getName(); this.courseTitle = course.getTitle();
        this.teacherName = course.getTeacher().getName(); this.value = value;
    }
    public String toString() {
        return studentName + " | " + courseTitle + " | " + teacherName + " | " + value;
    }
}

interface GradeArchive {
    void save(Grade grade);
    List<Grade> readAll();
}

class MemoryGradeArchive implements GradeArchive {
    private final List<Grade> grades = new ArrayList<>();
    public void save(Grade grade) {
        if (grade == null || grade.value < 2 || grade.value > 5)
            throw new IllegalArgumentException("Неверная оценка.");
        for (Grade old : grades) {
            if (old.studentId.equals(grade.studentId) && old.courseId.equals(grade.courseId))
                throw new IllegalStateException("Оценка уже выставлена.");
        }
        grades.add(grade);
    }
    public List<Grade> readAll() { return new ArrayList<>(grades); }
}

// Пример расширения: сохранение с журналом, без изменения GradingService.
class LoggedGradeArchive extends MemoryGradeArchive {
    public void save(Grade grade) {
        super.save(grade);
        System.out.println("Сохранена оценка: " + grade);
    }
}

class GradingService {
    private final GradeArchive archive;
    GradingService(GradeArchive archive) {
        if (archive == null) throw new IllegalArgumentException("Нет архива.");
        this.archive = archive;
    }
    void assign(Teacher actor, Course course, Student student, int value) {
        if (course == null || student == null)
            throw new IllegalArgumentException("Нет курса или студента.");
        course.requireTeacher(actor);
        if (course.getState() != CourseStage.COMPLETED)
            throw new IllegalStateException("Курс ещё не завершён.");
        if (!course.hasStudent(student)) throw new IllegalStateException("Не записан.");
        if (value < 2 || value > 5) throw new IllegalArgumentException("Оценка: 2..5.");
        archive.save(new Grade(student, course, value));
    }
}
