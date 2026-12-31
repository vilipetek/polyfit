// Plain test program without a framework. Prints every check and returns
// non-zero if one fails.

using PolyFit;

int checks = 0;
int failures = 0;

void Check(bool ok, string what)
{
    Console.WriteLine($"  {(ok ? "ok    " : "FAILED")}  {what}");
    checks++;
    if (!ok)
    {
        failures++;
    }
}

bool Near(double a, double b, double tolerance) => Math.Abs(a - b) <= tolerance;

bool Rejects(Action action)
{
    try
    {
        action();
    }
    catch (ArgumentException)
    {
        return true;
    }
    return false;
}

// Points on y = 3 - 2x + 0.5x^3 must give those coefficients back.
{
    double[] x = Enumerable.Range(-5, 11).Select(i => (double)i).ToArray();
    double[] y = x.Select(v => 3 - 2 * v + 0.5 * v * v * v).ToArray();
    var c = Polynomial.Fit(x, y, 3).Coefficients;
    Check(c.Count == 4, "degree 3 has 4 coefficients");
    Check(Near(c[0], 3, 1e-10) && Near(c[1], -2, 1e-10) &&
          Near(c[2], 0, 1e-10) && Near(c[3], 0.5, 1e-10),
          "coefficients of an exact polynomial are found");
}

// Worked by hand: the best line through (0,0), (1,2), (2,1) is y = 0.5 + 0.5x.
{
    var c = Polynomial.Fit([0, 1, 2], [0, 2, 1], 1).Coefficients;
    Check(Near(c[0], 0.5, 1e-12) && Near(c[1], 0.5, 1e-12), "best line is found");
}

Check(Near(Polynomial.Fit([7, 7, 7], [1, 2, 6], 0).Evaluate(0), 3, 1e-12),
      "degree 0 gives the mean");

Check(new Polynomial(1, 2, 3).Evaluate(2) == 17, "1 + 2x + 3x^2 at 2 is 17");

Check(Rejects(() => Polynomial.Fit([1, 2], [1], 1)), "different sizes are rejected");
Check(Rejects(() => Polynomial.Fit([], [], 0)), "no points are rejected");
Check(Rejects(() => Polynomial.Fit([1, 2], [1, 2], 2)), "too few points are rejected");
Check(Rejects(() => Polynomial.Fit([1, 1, 2], [1, 2, 3], 2)),
      "repeated x values do not count twice");
Check(Rejects(() => Polynomial.Fit([1, 2], [1, 2], -1)), "negative degree is rejected");

// A zero in the first place only works if rows are swapped.
{
    var x = new LuDecomposition(new double[,] { { 0, 2 }, { 4, 1 } }).Solve([6, 11]);
    Check(Near(x[0], 2, 1e-12) && Near(x[1], 3, 1e-12), "rows are swapped when needed");
}

Check(Rejects(() => new LuDecomposition(new double[,] { { 1, 2 }, { 2, 4 } })),
      "a singular matrix is rejected");
Check(Rejects(() => new LuDecomposition(new double[2, 3])), "a non-square matrix is rejected");

{
    double[] x = Enumerable.Range(0, 1024).Select(i => (double)i).ToArray();
    double[] y = x.Select(v => Math.Sin(v / 1024 * 2 * Math.PI)).ToArray();
    var polynomial = Polynomial.Fit(x, y, 9);
    double worst = x.Zip(y, (a, b) => Math.Abs(polynomial.Evaluate(a) - b)).Max();
    Check(worst < 1e-4, "degree 9 follows a sine wave closely");
}

// This method needs small x values, so years have to be counted from the start.
{
    double[] x = Enumerable.Range(0, 26).Select(t => (double)t).ToArray();
    double[] y = x.Select(t => 10 + 2 * t - 0.1 * t * t + 0.003 * t * t * t).ToArray();
    var polynomial = Polynomial.Fit(x, y, 3);
    double worst = x.Zip(y, (a, b) => Math.Abs(polynomial.Evaluate(a) - b)).Max();
    Check(worst < 1e-9, "a curve over 26 years, counted from 0, is found");
}

Console.WriteLine($"\n{checks - failures} of {checks} checks passed");
return failures == 0 ? 0 : 1;
