namespace PolyFit.Tests;

public class LuDecompositionTests
{
    [Fact]
    public void SwapsRowsWhenTheFirstPlaceIsZero()
    {
        double[] x = new LuDecomposition(new double[,] { { 0, 2 }, { 4, 1 } }).Solve([6, 11]);

        Assert.Equal(2, x[0], 1e-12);
        Assert.Equal(3, x[1], 1e-12);
    }

    [Fact]
    public void AvoidsDividingByATinyNumber()
    {
        // Both answers are almost exactly 1. Dividing by 1e-20 would give 0 and 1.
        double[] x = new LuDecomposition(new double[,] { { 1e-20, 1 }, { 1, 1 } }).Solve([1, 2]);

        Assert.Equal(1, x[0], 1e-12);
        Assert.Equal(1, x[1], 1e-12);
    }

    [Fact]
    public void LeavesTheMatrixUnchanged()
    {
        double[,] matrix = { { 1, 2 }, { 3, 4 } };

        _ = new LuDecomposition(matrix);

        Assert.Equal(new double[,] { { 1, 2 }, { 3, 4 } }, matrix);
    }

    [Fact]
    public void RejectsASingularMatrix()
    {
        Assert.Throws<ArgumentException>(() => new LuDecomposition(new double[,] { { 1, 2 }, { 2, 4 } }));
    }

    [Fact]
    public void RejectsAMatrixThatIsNotSquare()
    {
        // Without the extra column, this matrix would be fine.
        double[,] matrix = { { 1, 0, 0 }, { 0, 1, 0 } };

        Assert.Throws<ArgumentException>(() => new LuDecomposition(matrix));
    }

    [Fact]
    public void RejectsTheWrongNumberOfValues()
    {
        var identity = new LuDecomposition(new double[,] { { 1, 0 }, { 0, 1 } });

        Assert.Throws<ArgumentException>(() => identity.Solve([1]));
    }
}
