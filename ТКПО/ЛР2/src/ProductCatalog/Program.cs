using ProductCatalog.Domain;
using ProductCatalog.Repositories;
using ProductCatalog.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IProductRepository repository = new InMemoryProductRepository();
var catalog = new CatalogService(repository);

var toy = new Toy(Guid.NewGuid(), "Конструктор", 2490m, 6);
var television = new Television(Guid.NewGuid(), "Vision 55", 52990m, 55, "4K UHD");
var milk = new Milk(Guid.NewGuid(), "Фермерское", 119.90m, 3.2, DateOnly.FromDateTime(DateTime.Today.AddDays(5)));

catalog.Register(toy);
catalog.Register(television);
catalog.Register(milk);

Console.WriteLine("КАТАЛОГ ТОВАРОВ");
foreach (var description in catalog.GetDescriptions())
    Console.WriteLine($"- {description}");

Console.WriteLine($"\nОбщая стоимость: {catalog.CalculateTotalPrice():F2} руб.");
Console.WriteLine(toy.Play());
Console.WriteLine(television.ShowImage());
Console.WriteLine($"Молоко просрочено: {(milk.IsExpired(DateOnly.FromDateTime(DateTime.Today)) ? "да" : "нет")}");
