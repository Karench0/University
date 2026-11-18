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
        BuildingService service = new BuildingService(new MemoryBuildingRegistry());
        Theater theater = new Theater(1, "Городской театр", "Театральная, 1", 1500, 200);
        ProductionBuilding factory = new ProductionBuilding(2, "Корпус А", "Заводская, 7", 10000, 100);
        Hotel hotel = new Hotel(3, "Центральная", "Мира, 10", 1250, 40);
        service.Register(theater); service.Register(factory); service.Register(hotel);
        TicketSales boxOffice = theater;
        Production workshop = factory;
        RoomBooking reception = hotel;
        boxOffice.SellTickets(2); workshop.Produce(50); reception.BookRooms(3);
        foreach (string description in service.Descriptions()) Console.WriteLine(description);
        Console.WriteLine("Общая площадь: " + service.TotalArea().ToString("F2") + " м2");
        Console.WriteLine("Свободных мест в театре: " + theater.GetAvailableSeats());
        Console.WriteLine("Произведено единиц: " + factory.GetProducedUnits());
        Console.WriteLine("Свободных номеров: " + hotel.GetAvailableRooms());
        reception.ReleaseRooms(1);
        Console.WriteLine("После освобождения номера: " + hotel.GetAvailableRooms());
    }
}

interface BuildingInfo {
    public int GetId();
    public string GetName();
    public double GetArea();
    public string Description();
}
// ISP: отдельные интерфейсы только для нужных конкретному сооружению операций.
interface TicketSales { void SellTickets(int count); }
interface Production { void Produce(int units); }
interface RoomBooking { void BookRooms(int count); void ReleaseRooms(int count); }

// LSP: у всех наследников одинаковый договор ID, названия, площади и описания.
abstract class Building : BuildingInfo {
    private readonly int id;
    private readonly string name, address;
    private readonly double area;
    public Building(int id, string name, string address, double area) {
        if (id <= 0 || name == null || string.IsNullOrWhiteSpace(name) || address == null || string.IsNullOrWhiteSpace(address)
                || !double.IsFinite(area) || area <= 0 || area > 1_000_000_000)
            throw new ArgumentException("Неверные данные сооружения.");
        this.id = id; this.name = name; this.address = address; this.area = area;
    }
    public int GetId() { return id; }
    public string GetName() { return name; }
    public string GetAddress() { return address; }
    public double GetArea() { return area; }
    public abstract string Description();
    public static void Positive(int value) {
        if (value <= 0) throw new ArgumentException("Количество должно быть положительным.");
    }
}

class Theater : Building, TicketSales {
    private readonly int seats;
    private int sold;
    public Theater(int id, string name, string address, double area, int seats) : base(id, name, address, area) { Positive(seats); this.seats = seats;
    }
    public int GetAvailableSeats() { return seats - sold; }
    public void SellTickets(int count) {
        Positive(count);
        if (count > GetAvailableSeats()) throw new InvalidOperationException("Недостаточно свободных мест.");
        sold += count;
    }
    public override string Description() {
        return "Театр " + GetName() + ", " + GetAddress() + ", " + GetArea() + " м2, мест: " + seats;
    }
}

class ProductionBuilding : Building, Production {
    private readonly int maxBatchSize;
    private long produced;
    public ProductionBuilding(int id, string name, string address, double area, int maxBatchSize) : base(id, name, address, area) { Positive(maxBatchSize); this.maxBatchSize = maxBatchSize;
    }
    public long GetProducedUnits() { return produced; }
    public void Produce(int units) {
        Positive(units);
        if (units > maxBatchSize) throw new InvalidOperationException("Превышен размер партии.");
        produced = checked(produced + units);
    }
    public override string Description() {
        return "Производственный корпус " + GetName() + ", " + GetAddress() + ", " + GetArea()
                + " м2, партия до " + maxBatchSize;
    }
}

class Hotel : Building, RoomBooking {
    private readonly int rooms;
    private int occupied;
    public Hotel(int id, string name, string address, double area, int rooms) : base(id, name, address, area) { Positive(rooms); this.rooms = rooms;
    }
    public int GetAvailableRooms() { return rooms - occupied; }
    public void BookRooms(int count) {
        Positive(count);
        if (count > GetAvailableRooms()) throw new InvalidOperationException("Недостаточно свободных номеров.");
        occupied += count;
    }
    public void ReleaseRooms(int count) {
        Positive(count);
        if (count > occupied) throw new InvalidOperationException("Нельзя освободить больше занятых номеров.");
        occupied -= count;
    }
    public override string Description() {
        return "Гостиница " + GetName() + ", " + GetAddress() + ", " + GetArea() + " м2, номеров: " + rooms;
    }
}

interface BuildingRegistry {
    public void Add(Building building);
    public List<Building> All();
}

class MemoryBuildingRegistry : BuildingRegistry {
    private readonly List<Building> buildings = new List<Building>();
    public void Add(Building building) {
        if (building == null) throw new ArgumentException("Нет сооружения.");
        foreach (Building existing in buildings)
            if (existing.GetId() == building.GetId()) throw new InvalidOperationException("ID уже зарегистрирован.");
        buildings.Add(building);
    }
    public List<Building> All() { return new List<Building>(buildings); }
}

// DIP: сервис получает интерфейс BuildingRegistry через конструктор.
// LSP: TotalArea и Descriptions работают со всеми наследниками без проверки их типа.
class BuildingService {
    private readonly BuildingRegistry registry;
    public BuildingService(BuildingRegistry registry) {
        if (registry == null) throw new ArgumentException("Нет реестра.");
        this.registry = registry;
    }
    public void Register(Building building) { registry.Add(building); }
    public double TotalArea() {
        double total = 0;
        foreach (BuildingInfo building in registry.All()) total += building.GetArea();
        return total;
    }
    public List<string> Descriptions() {
        List<string> result = new List<string>();
        foreach (BuildingInfo building in registry.All()) result.Add(building.Description());
        return result;
    }
}
