// 1. Fits polynomials of growing degree to one period of a sine wave and shows
//    how far the worst point is off.
// 2. Fits a curve to the years 2000 to 2025, as they are and counted from 0.

using PolyFit;

double[] x = Enumerable.Range(0, 1024).Select(i => (double)i).ToArray();
double[] y = x.Select(v => Math.Sin(v / 1024 * 2 * Math.PI)).ToArray();

Console.WriteLine("Sine wave, x from 0 to 1023\n\ndegree  worst error");
for (int degree = 1; degree <= 17; degree += 2)
{
    Console.WriteLine($"{degree,6}  {WorstError(x, y, degree):0.0e+00}");
}

// The points are exactly on a curve of degree 3, so the error should be 0.
double[] sinceStart = Enumerable.Range(0, 26).Select(t => (double)t).ToArray();
double[] years = sinceStart.Select(t => 2000 + t).ToArray();
double[] values = sinceStart.Select(t => 10 + 2 * t - 0.1 * t * t + 0.003 * t * t * t).ToArray();

Console.WriteLine("\nCurve of degree 3 over 26 years\n\nx values      worst error");
Console.WriteLine($"2000 to 2025  {WorstError(years, values, 3):0.0e+00}");
Console.WriteLine($"0 to 25       {WorstError(sinceStart, values, 3):0.0e+00}");

// How far the fitted polynomial is off at the worst point.
static double WorstError(double[] x, double[] y, int degree)
{
    var polynomial = Polynomial.Fit(x, y, degree);
    return x.Zip(y, (a, b) => Math.Abs(polynomial.Evaluate(a) - b)).Max();
}
