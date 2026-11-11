namespace TetrisFactory;
public abstract class Piece
{
    public string Name { get; }
    private readonly string[] rows;
    protected Piece(string name, string[] rows) { Name = name; this.rows = rows; }
    public int CellCount
    {
        get
        {
            int count = 0;
            foreach (string row in rows) foreach (char cell in row) if (cell == '#') count++;
            return count;
        }
    }
    public string Draw() => string.Join(Environment.NewLine, rows);
}
public class Tetromino : Piece
{
    public Tetromino(int index) : base(Names[index], Shapes[index]) { }
    private static readonly string[] Names = { "I", "O", "T", "S", "Z", "J", "L" };
    private static readonly string[][] Shapes =
    {
        new[] { "####" }, new[] { "##", "##" }, new[] { "###", ".#." },
        new[] { ".##", "##." }, new[] { "##.", ".##" },
        new[] { "#..", "###" }, new[] { "..#", "###" }
    };
}
public class SuperPiece : Piece
{
    public SuperPiece(int index) : base(index == 0 ? "SuperCross" : "SuperLine",
        index == 0 ? new[] { ".#.", "###", ".#." } : new[] { "######" }) { }
}
