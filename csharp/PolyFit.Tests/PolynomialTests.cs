namespace PolyFit.Tests;

public class PolynomialTests
{
    [Fact]
    public void FindsTheCoefficientsOfAnExactPolynomial()
    {
        // Points on y = 3 - 2x + 0.5x^3 must give those coefficients back.
        double[] x = Enumerable.Range(-5, 11).Select(i => (double)i).ToArray();
        double[] y = x.Select(v => 3 - 2 * v + 0.5 * v * v * v).ToArray();

        AssertCoefficients([3, -2, 0, 0.5], Polynomial.Fit(x, y, 3), 1e-10);
    }

    [Fact]
    public void FindsTheBestLine()
    {
        // Worked by hand: the best line through (0,0), (1,2), (2,1) is y = 0.5 + 0.5x.
        AssertCoefficients([0.5, 0.5], Polynomial.Fit([0, 1, 2], [0, 2, 1], 1), 1e-12);
    }

    [Fact]
    public void DegreeZeroGivesTheMean()
    {
        AssertCoefficients([3], Polynomial.Fit([7, 7, 7], [1, 2, 6], 0), 1e-12);
    }

    [Fact]
    public void FollowsASineWaveClosely()
    {
        double[] x = Enumerable.Range(0, 1024).Select(i => (double)i).ToArray();
        double[] y = x.Select(v => Math.Sin(v / 1024 * 2 * Math.PI)).ToArray();

        Assert.InRange(WorstError(Polynomial.Fit(x, y, 9), x, y), 0, 1e-4);
    }

    [Fact]
    public void FindsACurveOverYearsCountedFromZero()
    {
        // This method needs small x values. With 2000 to 2025 the error is large.
        double[] x = Enumerable.Range(0, 26).Select(t => (double)t).ToArray();
        double[] y = x.Select(t => 10 + 2 * t - 0.1 * t * t + 0.003 * t * t * t).ToArray();

        Assert.InRange(WorstError(Polynomial.Fit(x, y, 3), x, y), 0, 1e-9);
    }

    [Fact]
    public void EvaluatesAtAPoint()
    {
        // 1 + 2x + 3x^2 at 2 is 1 + 4 + 12.
        Assert.Equal(17, new Polynomial(1, 2, 3).Evaluate(2));
    }

    [Fact]
    public void KeepsItsOwnCopyOfTheCoefficients()
    {
        double[] coefficients = [1, 2, 3];
        var polynomial = new Polynomial(coefficients);

        coefficients[0] = 99;

        Assert.Equal([1, 2, 3], polynomial.Coefficients);
    }

    [Fact]
    public void RejectsDifferentLengths()
    {
        Assert.Throws<ArgumentException>(() => Polynomial.Fit([1, 2], [1], 1));
    }

    [Fact]
    public void RejectsNoPoints()
    {
        Assert.Throws<ArgumentException>(() => Polynomial.Fit([], [], 0));
    }

    [Fact]
    public void RejectsTooFewPoints()
    {
        Assert.Throws<ArgumentException>(() => Polynomial.Fit([1, 2], [1, 2], 2));
    }

    [Fact]
    public void DoesNotCountRepeatedXValuesTwice()
    {
        var error = Assert.Throws<ArgumentException>(() => Polynomial.Fit([1, 1, 2], [1, 2, 3], 2));

        Assert.StartsWith("Not enough different x values", error.Message);
    }

    [Fact]
    public void RejectsANegativeDegree()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Polynomial.Fit([1, 2], [1, 2], -1));
    }

    private static void AssertCoefficients(double[] expected, Polynomial actual, double tolerance)
    {
        Assert.Equal(expected.Length, actual.Coefficients.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], actual.Coefficients[i], tolerance);
        }
    }

    private static double WorstError(Polynomial polynomial, double[] x, double[] y)
    {
        return x.Zip(y, (a, b) => Math.Abs(polynomial.Evaluate(a) - b)).Max();
    }
}
