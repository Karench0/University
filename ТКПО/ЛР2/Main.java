import java.util.*;

public class Main {
    public static void main(String[] args) {
        BuildingService service = new BuildingService(new MemoryBuildingRegistry());
        Theater theater = new Theater(1, "Городской театр", "Театральная, 1", 1500, 200);
        ProductionBuilding factory = new ProductionBuilding(2, "Корпус А", "Заводская, 7", 10000, 100);
        Hotel hotel = new Hotel(3, "Центральная", "Мира, 10", 1250, 40);
        service.register(theater); service.register(factory); service.register(hotel);
        TicketSales boxOffice = theater;
        Production workshop = factory;
        RoomBooking reception = hotel;
        boxOffice.sellTickets(2); workshop.produce(50); reception.bookRooms(3);
        for (String description : service.descriptions()) System.out.println(description);
        System.out.printf(Locale.ROOT, "Общая площадь: %.2f м2%n", service.totalArea());
        System.out.println("Свободных мест в театре: " + theater.getAvailableSeats());
        System.out.println("Произведено единиц: " + factory.getProducedUnits());
        System.out.println("Свободных номеров: " + hotel.getAvailableRooms());
        reception.releaseRooms(1);
        System.out.println("После освобождения номера: " + hotel.getAvailableRooms());
    }
}

interface BuildingInfo {
    int getId();
    String getName();
    double getArea();
    String description();
}
interface TicketSales { void sellTickets(int count); }
interface Production { void produce(int units); }
interface RoomBooking { void bookRooms(int count); void releaseRooms(int count); }

abstract class Building implements BuildingInfo {
    private final int id;
    private final String name, address;
    private final double area;
    Building(int id, String name, String address, double area) {
        if (id <= 0 || name == null || name.isBlank() || address == null || address.isBlank()
                || !Double.isFinite(area) || area <= 0 || area > 1_000_000_000)
            throw new IllegalArgumentException("Неверные данные сооружения.");
        this.id = id; this.name = name; this.address = address; this.area = area;
    }
    public int getId() { return id; }
    public String getName() { return name; }
    String getAddress() { return address; }
    public double getArea() { return area; }
    public abstract String description();
    static void positive(int value) {
        if (value <= 0) throw new IllegalArgumentException("Количество должно быть положительным.");
    }
}

class Theater extends Building implements TicketSales {
    private final int seats;
    private int sold;
    Theater(int id, String name, String address, double area, int seats) {
        super(id, name, address, area); positive(seats); this.seats = seats;
    }
    int getAvailableSeats() { return seats - sold; }
    public void sellTickets(int count) {
        positive(count);
        if (count > getAvailableSeats()) throw new IllegalStateException("Недостаточно свободных мест.");
        sold += count;
    }
    public String description() {
        return "Театр " + getName() + ", " + getAddress() + ", " + getArea() + " м2, мест: " + seats;
    }
}

class ProductionBuilding extends Building implements Production {
    private final int maxBatchSize;
    private long produced;
    ProductionBuilding(int id, String name, String address, double area, int maxBatchSize) {
        super(id, name, address, area); positive(maxBatchSize); this.maxBatchSize = maxBatchSize;
    }
    long getProducedUnits() { return produced; }
    public void produce(int units) {
        positive(units);
        if (units > maxBatchSize) throw new IllegalStateException("Превышен размер партии.");
        produced = Math.addExact(produced, units);
    }
    public String description() {
        return "Производственный корпус " + getName() + ", " + getAddress() + ", " + getArea()
                + " м2, партия до " + maxBatchSize;
    }
}

class Hotel extends Building implements RoomBooking {
    private final int rooms;
    private int occupied;
    Hotel(int id, String name, String address, double area, int rooms) {
        super(id, name, address, area); positive(rooms); this.rooms = rooms;
    }
    int getAvailableRooms() { return rooms - occupied; }
    public void bookRooms(int count) {
        positive(count);
        if (count > getAvailableRooms()) throw new IllegalStateException("Недостаточно свободных номеров.");
        occupied += count;
    }
    public void releaseRooms(int count) {
        positive(count);
        if (count > occupied) throw new IllegalStateException("Нельзя освободить больше занятых номеров.");
        occupied -= count;
    }
    public String description() {
        return "Гостиница " + getName() + ", " + getAddress() + ", " + getArea() + " м2, номеров: " + rooms;
    }
}

interface BuildingRegistry {
    void add(Building building);
    List<Building> all();
}

class MemoryBuildingRegistry implements BuildingRegistry {
    private final List<Building> buildings = new ArrayList<>();
    public void add(Building building) {
        if (building == null) throw new IllegalArgumentException("Нет сооружения.");
        for (Building existing : buildings)
            if (existing.getId() == building.getId()) throw new IllegalStateException("ID уже зарегистрирован.");
        buildings.add(building);
    }
    public List<Building> all() { return new ArrayList<>(buildings); }
}

class BuildingService {
    private final BuildingRegistry registry;
    BuildingService(BuildingRegistry registry) {
        if (registry == null) throw new IllegalArgumentException("Нет реестра.");
        this.registry = registry;
    }
    void register(Building building) { registry.add(building); }
    double totalArea() {
        double total = 0;
        for (BuildingInfo building : registry.all()) total += building.getArea();
        return total;
    }
    List<String> descriptions() {
        List<String> result = new ArrayList<>();
        for (BuildingInfo building : registry.all()) result.add(building.description());
        return result;
    }
}
