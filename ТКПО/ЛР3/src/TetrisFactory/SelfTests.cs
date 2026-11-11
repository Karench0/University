using Checks;
namespace TetrisFactory;
public static class SelfTests
{
    public static void Run()
    {
        for (int i = 0; i < 7; i++) Check.True(new Tetromino(i).CellCount == 4, "тетромино "+i);
        for (int i = 0; i < 2; i++) Check.True(new SuperPiece(i).CellCount > 4, "суперфигура "+i);
        var a = new PieceGenerator(18); var b = new PieceGenerator(18);
        var names = new HashSet<string>(); int supers = 0;
        bool same = true;
        for (int i = 0; i < 200; i++)
        {
            Piece first = a.Next(); Piece second = b.Next();
            same = same && first.Name == second.Name && first.Draw() == second.Draw();
            names.Add(first.Name); if (first.CellCount > 4) supers++;
        }
        Check.True(same, "воспроизводимость 200 фигур");
        Check.True(names.Count == 9, "все 9 фигур конечного набора появляются");
        Check.True(supers > 0 && supers < 200, "обычные и суперфигуры");
        Check.True(new NormalCreator(new Random(18)).CreatePiece() is Tetromino, "обычный фабричный метод");
        Check.True(new SuperCreator(new Random(18)).CreatePiece() is SuperPiece, "супер фабричный метод");
    }
}
