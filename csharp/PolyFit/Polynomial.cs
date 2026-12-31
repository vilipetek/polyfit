namespace PolyFit;

/// <summary>A polynomial c[0] + c[1]*x + c[2]*x^2 + ...</summary>
public sealed class Polynomial
{
    private readonly double[] _coefficients;

    /// <param name="coefficients">Coefficients, starting with the constant.</param>
    public Polynomial(params double[] coefficients)
    {
        _coefficients = (double[])coefficients.Clone();
    }

    /// <summary>Coefficients, starting with the constant.</summary>
    public IReadOnlyList<double> Coefficients => _coefficients;

    /// <summary>
    /// Finds the polynomial of the given degree that is closest to the points
    /// (x[i], y[i]) in the least squares sense.
    /// </summary>
    /// <remarks>
    /// Solves the normal equations XᵀX * c = Xᵀy, where each row of X holds
    /// the powers 1, x, x², ... of one point.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// x and y differ in length, there are not enough different x values, or
    /// the equations cannot be solved in double precision.
    /// </exception>
    public static Polynomial Fit(double[] x, double[] y, int degree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        if (x.Length != y.Length)
        {
            throw new ArgumentException("x and y differ in length");
        }
        if (x.Distinct().Count() <= degree)
        {
            throw new ArgumentException("Not enough different x values", nameof(x));
        }

        // Add up XᵀX and Xᵀy one point at a time. X itself is never stored.
        int size = degree + 1;
        var xtx = new double[size, size];
        var xty = new double[size];
        var powers = new double[size];
        for (int i = 0; i < x.Length; i++)
        {
            powers[0] = 1;
            for (int k = 1; k < size; k++)
            {
                powers[k] = powers[k - 1] * x[i];
            }

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    xtx[row, col] += powers[row] * powers[col];
                }
                xty[row] += powers[row] * y[i];
            }
        }

        return new Polynomial(new LuDecomposition(xtx).Solve(xty));
    }

    /// <summary>Value of the polynomial at x, computed with Horner's method.</summary>
    public double Evaluate(double x)
    {
        double result = 0;
        for (int i = _coefficients.Length - 1; i >= 0; i--)
        {
            result = result * x + _coefficients[i];
        }
        return result;
    }
}
