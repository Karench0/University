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
        Theater theater = new Theater(1, "Театр", "Адрес 1", 100, 2);
        ProductionBuilding factory = new ProductionBuilding(2, "Корпус", "Адрес 2", 200, 5);
        Hotel hotel = new Hotel(3, "Отель", "Адрес 3", 300, 2);
        Building[] all = {theater, factory, hotel};
        BuildingService service = new BuildingService(new MemoryBuildingRegistry());
        foreach (Building b in all) service.Register(b);
        Near(600, service.TotalArea(), "LSP: сумма площадей всех наследников");
        Check(service.Descriptions().Count == 3, "LSP: полиморфные описания");
        Check(theater.Description().Contains("Театр") && hotel.Description().Contains("Отель"), "описания объектов");
        TicketSales tickets = theater; tickets.SellTickets(2);
        Check(theater.GetAvailableSeats() == 0, "ISP: продажа билетов через узкий интерфейс");
        BadState(() => tickets.SellTickets(1), "театр заполнен");
        Check(theater.GetAvailableSeats() == 0, "неудачная продажа не меняет остаток");
        Production production = factory; production.Produce(5); production.Produce(2);
        Check(factory.GetProducedUnits() == 7, "ISP: накопление выпуска продукции");
        BadState(() => production.Produce(6), "слишком большая партия");
        Check(factory.GetProducedUnits() == 7, "отказ не меняет выпуск");
        RoomBooking booking = hotel; booking.BookRooms(2);
        Check(hotel.GetAvailableRooms() == 0, "ISP: бронирование номеров");
        BadState(() => booking.BookRooms(1), "гостиница заполнена");
        BadState(() => booking.ReleaseRooms(3), "лишнее освобождение");
        booking.ReleaseRooms(1);
        Check(hotel.GetAvailableRooms() == 1, "освобождение номера");
        Near(600, service.TotalArea(), "общий договор не меняется после специальных операций");
        foreach (int count in new int[] {0, -1}) {
            BadArgument(() => tickets.SellTickets(count), "неверное число билетов");
            BadArgument(() => production.Produce(count), "неверный размер партии");
            BadArgument(() => booking.BookRooms(count), "неверное число броней");
            BadArgument(() => booking.ReleaseRooms(count), "неверное число освобождений");
        }
        BadArgument(() => new Theater(0, "Т", "А", 1, 1), "нулевой ID");
        BadArgument(() => new Theater(1, " ", "А", 1, 1), "пустое название");
        BadArgument(() => new Theater(1, "Т", null, 1, 1), "нет адреса");
        foreach (double area in new double[] {0, -1, double.NaN, double.PositiveInfinity, 1_000_000_001})
            BadArgument(() => new Hotel(1, "О", "А", area, 1), "неверная площадь");
        Near(1_000_000_000, new Hotel(10, "Большой", "А", 1_000_000_000, 1).GetArea(), "верхняя граница площади");
        BadArgument(() => new Theater(1, "Т", "А", 1, 0), "нет мест");
        BadArgument(() => new ProductionBuilding(1, "К", "А", 1, 0), "нулевая партия");
        BadArgument(() => new Hotel(1, "О", "А", 1, -1), "неверное число номеров");
        BadArgument(() => new BuildingService(null), "нет реестра");
        BadArgument(() => service.Register(null), "нет сооружения");
        BadState(() => service.Register(new Hotel(1, "Дубликат", "А", 1, 1)), "повторный ID");
        MemoryBuildingRegistry registry = new MemoryBuildingRegistry(); registry.Add(theater);
        registry.All().Clear(); Check(registry.All().Count == 1, "реестр возвращает копию");
        BuildingRegistry replacement = new TestRegistry();
        BuildingService another = new BuildingService(replacement);
        foreach (Building b in all) another.Register(b);
        Near(service.TotalArea(), another.TotalArea(), "DIP: другой реестр без изменения сервиса");
        Check(another.Descriptions().SequenceEqual(service.Descriptions()), "DIP: одинаковый результат сервиса");
    }

    private static int checks;
    private static void Check(bool value, string name) {
        if (!value) throw new Exception(name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }
    private static void Near(double expected, double actual, string name) {
        Check(double.IsFinite(actual) && Math.Abs(expected - actual)
                <= 1e-8 * Math.Max(1, Math.Abs(expected)), name);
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

    private class TestRegistry : BuildingRegistry {
        private readonly IDictionary<int, Building> data = new SortedDictionary<int, Building>();
        public void Add(Building building) {
            if (building == null) throw new ArgumentException("Нет сооружения.");
            if (data.ContainsKey(building.GetId())) throw new InvalidOperationException("ID уже зарегистрирован.");
            data.Add(building.GetId(), building);
        }
        public List<Building> All() { return new List<Building>(data.Values); }
    }
}
