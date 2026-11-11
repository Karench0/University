import java.util.*;

public class Tests {
    public static void main(String[] args) {
        tests();
        summary();
    }

    private static void tests() {
        Theater theater = new Theater(1, "Театр", "Адрес 1", 100, 2);
        ProductionBuilding factory = new ProductionBuilding(2, "Корпус", "Адрес 2", 200, 5);
        Hotel hotel = new Hotel(3, "Отель", "Адрес 3", 300, 2);
        Building[] all = {theater, factory, hotel};
        BuildingService service = new BuildingService(new MemoryBuildingRegistry());
        for (Building b : all) service.register(b);
        near(600, service.totalArea(), "LSP: сумма площадей всех наследников");
        check(service.descriptions().size() == 3, "LSP: полиморфные описания");
        check(theater.description().contains("Театр") && hotel.description().contains("Отель"), "описания объектов");
        TicketSales tickets = theater; tickets.sellTickets(2);
        check(theater.getAvailableSeats() == 0, "ISP: продажа билетов через узкий интерфейс");
        badState(() -> tickets.sellTickets(1), "театр заполнен");
        check(theater.getAvailableSeats() == 0, "неудачная продажа не меняет остаток");
        Production production = factory; production.produce(5); production.produce(2);
        check(factory.getProducedUnits() == 7, "ISP: накопление выпуска продукции");
        badState(() -> production.produce(6), "слишком большая партия");
        check(factory.getProducedUnits() == 7, "отказ не меняет выпуск");
        RoomBooking booking = hotel; booking.bookRooms(2);
        check(hotel.getAvailableRooms() == 0, "ISP: бронирование номеров");
        badState(() -> booking.bookRooms(1), "гостиница заполнена");
        badState(() -> booking.releaseRooms(3), "лишнее освобождение");
        booking.releaseRooms(1);
        check(hotel.getAvailableRooms() == 1, "освобождение номера");
        near(600, service.totalArea(), "общий договор не меняется после специальных операций");
        for (int count : new int[] {0, -1}) {
            badArgument(() -> tickets.sellTickets(count), "неверное число билетов");
            badArgument(() -> production.produce(count), "неверный размер партии");
            badArgument(() -> booking.bookRooms(count), "неверное число броней");
            badArgument(() -> booking.releaseRooms(count), "неверное число освобождений");
        }
        badArgument(() -> new Theater(0, "Т", "А", 1, 1), "нулевой ID");
        badArgument(() -> new Theater(1, " ", "А", 1, 1), "пустое название");
        badArgument(() -> new Theater(1, "Т", null, 1, 1), "нет адреса");
        for (double area : new double[] {0, -1, Double.NaN, Double.POSITIVE_INFINITY, 1_000_000_001})
            badArgument(() -> new Hotel(1, "О", "А", area, 1), "неверная площадь");
        near(1_000_000_000, new Hotel(10, "Большой", "А", 1_000_000_000, 1).getArea(), "верхняя граница площади");
        badArgument(() -> new Theater(1, "Т", "А", 1, 0), "нет мест");
        badArgument(() -> new ProductionBuilding(1, "К", "А", 1, 0), "нулевая партия");
        badArgument(() -> new Hotel(1, "О", "А", 1, -1), "неверное число номеров");
        badArgument(() -> new BuildingService(null), "нет реестра");
        badArgument(() -> service.register(null), "нет сооружения");
        badState(() -> service.register(new Hotel(1, "Дубликат", "А", 1, 1)), "повторный ID");
        MemoryBuildingRegistry registry = new MemoryBuildingRegistry(); registry.add(theater);
        registry.all().clear(); check(registry.all().size() == 1, "реестр возвращает копию");
        BuildingRegistry replacement = new TestRegistry();
        BuildingService another = new BuildingService(replacement);
        for (Building b : all) another.register(b);
        near(service.totalArea(), another.totalArea(), "DIP: другой реестр без изменения сервиса");
        check(another.descriptions().equals(service.descriptions()), "DIP: одинаковый результат сервиса");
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
    private static void badState(Runnable action, String name) {
        try { action.run(); }
        catch (IllegalStateException ex) { check(true, name); return; }
        throw new AssertionError("Не отклонена операция: " + name);
    }
    private static void summary() {
        System.out.println("Проверок: " + checks + ". Ошибок: 0.");
    }

    private static class TestRegistry implements BuildingRegistry {
        private final Map<Integer, Building> data = new TreeMap<>();
        public void add(Building building) {
            if (building == null) throw new IllegalArgumentException("Нет сооружения.");
            if (data.containsKey(building.getId())) throw new IllegalStateException("ID уже зарегистрирован.");
            data.put(building.getId(), building);
        }
        public List<Building> all() { return new ArrayList<>(data.values()); }
    }
}
