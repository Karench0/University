namespace TetrisFactory;
public abstract class PieceCreator
{
    protected readonly Random random;
    protected PieceCreator(Random random) { this.random = random; }
    public abstract Piece CreatePiece();
    public string CreateAndDraw()
    {
        Piece piece = CreatePiece();
        return $"{piece.Name}, клеток: {piece.CellCount}\n{piece.Draw()}";
    }
}
public class NormalCreator : PieceCreator
{
    public NormalCreator(Random random) : base(random) { }
    public override Piece CreatePiece() => new Tetromino(random.Next(7));
}
public class SuperCreator : PieceCreator
{
    public SuperCreator(Random random) : base(random) { }
    public override Piece CreatePiece() => new SuperPiece(random.Next(2));
}
public class PieceGenerator
{
    private readonly Random random;
    private readonly PieceCreator normal;
    private readonly PieceCreator super;
    public PieceGenerator(int seed)
    {
        random = new Random(seed);
        normal = new NormalCreator(random);
        super = new SuperCreator(random);
    }
    public Piece Next()
    {
        // С вероятностью 1/5 выбирается создатель суперфигур.
        PieceCreator creator = random.Next(5) == 0 ? super : normal;
        return creator.CreatePiece();
    }
}
