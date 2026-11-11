using System.Text;
using TetrisFactory;
Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--test")) return Checks.Check.Run(SelfTests.Run);
int seed = 18;
if (args.Length != 0 &&
    (args.Length != 2 || args[0] != "--seed" || !int.TryParse(args[1], out seed)))
{ Console.Error.WriteLine("Использование: --seed целое_число"); return 1; }
Console.WriteLine($"Seed: {seed}. Случайная последовательность:");
var generator = new PieceGenerator(seed);
for (int i = 0; i < 15; i++)
{
    Piece p = generator.Next();
    Console.WriteLine($"{p.Name}: {p.CellCount} клеток\n{p.Draw()}\n");
}
Console.WriteLine("Отдельная гарантированная демонстрация создателя суперфигур:");
Console.WriteLine(new SuperCreator(new Random(seed)).CreateAndDraw());
return 0;
