using ProductCatalog.Domain;
using ProductCatalog.Repositories;
using ProductCatalog.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var tests = new (string Name, Action Body)[]
{
    ("Все наследники Product рассчитываются одинаково (LSP)", TestLspTotal),
    ("Сервис работает через абстракцию хранилища (DIP)", TestDip),
    ("Игрушка реализует только свою возможность (ISP)", TestToy),
    ("Телевизор выводит изображение", TestTelevision),
    ("Молоко определяет истечение срока", TestMilkExpiration),
    ("Отрицательная цена отклоняется", TestNegativePrice),
    ("Дубликат ID отклоняется", TestDuplicateId),
    ("Описания создаются полиморфно", TestDescriptions)
};

var passed = 0;
foreach (var test in tests)
{
    try
    {
        test.Body();
        passed++;
        Console.WriteLine($"[PASS] {test.Name}");
    }
    catch (Exception error)
    {
        Console.WriteLine($"[FAIL] {test.Name}: {error.Message}");
    }
}

Console.WriteLine($"\nИтог: {passed} из {tests.Length} тестов пройдено.");
return passed == tests.Length ? 0 : 1;

static Product[] SampleProducts() =>
[
    new Toy(Guid.NewGuid(), "Мяч", 100m, 3),
    new Television(Guid.NewGuid(), "TV", 200m, 32, "Full HD"),
    new Milk(Guid.NewGuid(), "Молоко", 50m, 3.2, new DateOnly(2030, 1, 1))
];

static void TestLspTotal()
{
    var repo = new InMemoryProductRepository();
    var service = new CatalogService(repo);
    foreach (Product product in SampleProducts()) service.Register(product);
    Equal(350m, service.CalculateTotalPrice());
}

static void TestDip()
{
    IProductRepository repo = new StubRepository(SampleProducts());
    var service = new CatalogService(repo);
    Equal(3, service.GetDescriptions().Count);
}

static void TestToy()
{
    IPlayable toy = new Toy(Guid.NewGuid(), "Робот", 500m, 6);
    True(toy.Play().Contains("готова к игре"));
}

static void TestTelevision()
{
    IDisplayable tv = new Television(Guid.NewGuid(), "TV", 500m, 43, "4K");
    True(tv.ShowImage().Contains("4K"));
}

static void TestMilkExpiration()
{
    IExpirable milk = new Milk(Guid.NewGuid(), "Молоко", 80m, 2.5, new DateOnly(2026, 9, 19));
    True(milk.IsExpired(new DateOnly(2026, 9, 20)));
    True(!milk.IsExpired(new DateOnly(2026, 9, 19)));
}

static void TestNegativePrice() => Throws<ArgumentOutOfRangeException>(
    () => new Toy(Guid.NewGuid(), "Кукла", -1m, 3));

static void TestDuplicateId()
{
    var id = Guid.NewGuid();
    var repo = new InMemoryProductRepository();
    repo.Add(new Toy(id, "Мяч", 100m, 3));
    Throws<InvalidOperationException>(() => repo.Add(new Toy(id, "Кубики", 200m, 3)));
}

static void TestDescriptions()
{
    var repo = new InMemoryProductRepository();
    var service = new CatalogService(repo);
    foreach (Product product in SampleProducts()) service.Register(product);
    var descriptions = service.GetDescriptions();
    True(descriptions.Any(text => text.StartsWith("Игрушка")));
    True(descriptions.Any(text => text.StartsWith("Телевизор")));
    True(descriptions.Any(text => text.StartsWith("Молоко")));
}

static void Equal<T>(T expected, T actual) where T : notnull
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new Exception($"Ожидалось {expected}, получено {actual}.");
}

static void True(bool condition)
{
    if (!condition) throw new Exception("Условие ложно.");
}

static void Throws<TException>(Action action) where TException : Exception
{
    try { action(); }
    catch (TException) { return; }
    throw new Exception($"Ожидалось исключение {typeof(TException).Name}.");
}

sealed class StubRepository(IEnumerable<Product> products) : IProductRepository
{
    private readonly List<Product> _products = [.. products];
    public void Add(Product product) => _products.Add(product);
    public IReadOnlyCollection<Product> GetAll() => _products.AsReadOnly();
}
