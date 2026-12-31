# Polynomial fitting from scratch, in two ways

This fits a polynomial to data points, like `polyfit` in MATLAB. There is a
C++17 version and a C# version, both small, written from scratch and without
dependencies.

![A noisy sine wave and the polynomial fitted to it](docs/fit.svg)

C++ (header-only):

```cpp
#include "polyfit.hpp"

std::vector<double> c = polyfit::fit(x, y, 3);   // y = c[0] + c[1]*x + ...
double value = polyfit::evaluate(c, 2.5);
```

C#:

```csharp
using PolyFit;

Polynomial p = Polynomial.Fit(x, y, 3);          // p.Coefficients[0] is the constant
double value = p.Evaluate(2.5);
```

Unlike MATLAB, the coefficients start with the constant.

I originally published this on my blog, the C++ version in 2013 and the C#
version in 2014, and just got around to moving it to GitHub. To run it, go to
[Try it yourself](#try-it-yourself).

The two versions solve the same problem with different methods: C++ uses QR
decomposition and C# uses LU decomposition. Below I explain how both work and
compare how accurate they are.

## Fitting as a set of equations

We have points (x, y) and want a polynomial that passes as close to them as
possible. For degree 2 that is:

```
y = c0 + c1*x + c2*x²
```

The x values are known, so their powers are just numbers. Only the coefficients
are unknown, and in those the equation is linear. Every point gives one
equation, and together they form a matrix with one row per point:

```
| 1  x0  x0² |   | c0 |   | y0 |
| 1  x1  x1² | * | c1 | = | y1 |
| 1  x2  x2² |   | c2 |   | y2 |
| 1  x3  x3² |            | y3 |
```

In short, `X * c = y`. There are more equations than unknowns, so normally no
exact solution exists. We look for the `c` with the smallest sum of squared
errors.

## C#: normal equations and LU

Multiplying both sides by the transpose of X gives a small square system, called
the normal equations:

```
XᵀX * c = Xᵀy
```

For degree 2 that is a 3 by 3 matrix, no matter how many points there are, and
its solution is exactly the least squares answer. Any method for linear
equations will do. The C# version uses LU decomposition. It adds up XᵀX one
point at a time and never stores X, so it needs little memory.

## C++: QR directly on the data

QR turns X into an upper triangle by rotating pairs of rows. Each rotation,
called a Givens rotation, makes one element zero:

```cpp
const double length = std::hypot(a(col, col), a(row, col));
const double c = a(col, col) / length;
const double s = a(row, col) / length;
```

A rotation does not change lengths, so it does not change which solution is
closest. Once only a triangle is left, the coefficients are calculated from the
bottom row up.

The rotations are applied to X itself, and to y at the same time. The matrix Q
is never needed, so it is not stored.

## Why QR is more accurate

A `double` holds about 16 significant digits. With x values up to 1023, the
powers in X already cover a large range, and in XᵀX that range is squared. The
digits that are rounded away there are lost, whichever method solves the
equations afterwards. QR does not need XᵀX, so it avoids this.

It also means that calculating XᵀX first and then solving it with QR does not
help.

## How much it matters

I fitted one period of a sine wave, sampled at x = 0 to 1023, and looked at the
worst error:

| Degree | LU (C#) | QR (C++) |
|---:|---:|---:|
| 5 | 1.6e-02 | 1.6e-02 |
| 9 | 1.6e-05 | 1.6e-05 |
| 11 | 1.6e-06 | 2.9e-07 |
| 13 | 1.3e-06 | 3.6e-09 |
| 17 | 1.1e-06 | 2.3e-13 |

![Worst error by polynomial degree for both methods](docs/accuracy.svg)

Up to degree 9 both are equally good. After that, LU stays at an error of about
1e-06, and QR continues down to 2.3e-13.

I also ran two experiments that are not part of the project. The first was QR on
XᵀX, and it got stuck at about the same point as LU. The second was the LU
method in C++, to be sure that this is not a difference between C++ and C#. The
errors were the same as in C#.

## The same problem with years

High degrees are rare in practice, so I also tried a curve of degree 3 over the
years 2000 to 2025. The 26 points lie exactly on the curve and go up to 44, so
the error should be close to zero:

| x values | LU (C#) | QR (C++) |
|---|---:|---:|
| 2000 to 2025 | 4.7e-01 | 4.0e-08 |
| 0 to 25 | 2.6e-13 | 1.1e-14 |

With the years as they are, LU is off by almost half a unit, and there is no
warning. The largest sum in XᵀX is about 1.7e21, and at that size two
neighbouring `double` values are 262144 apart. The years are almost the same
compared to their size, and the difference between them is lost in the rounding.

The fix is to count the years from the first one:

```csharp
double[] sinceStart = years.Select(year => year - years[0]).ToArray();
Polynomial p = Polynomial.Fit(sinceStart, values, 3);
double value = p.Evaluate(2025 - years[0]);
```

Remember to subtract the same number when you evaluate the polynomial.

## Which one should you use?

If the degree is low and your x values start near zero, both give practically
the same answer, and LU needs less memory. In all other cases I would use QR.

With either version:

- **Start with a low degree.** A high degree follows the noise instead of the
  data.
- **If your x values are large, subtract the first one from all of them.** This
  applies to years, timestamps and similar numbers.
- **If you need a high degree, scale x to a small range,** such as -1 to 1.
- **You need more different x values than the degree.** Otherwise many
  polynomials fit equally well, and both versions report an error.
- **Remove missing values (NaN) and infinity first.** The input is not checked
  for them, and they usually turn every coefficient into NaN.

## Try it yourself

You need `g++` and `gdb` for the C++ version and the .NET 10 SDK for the C#
version. Each version works without the other. The VS Code setup for C++ is made
for Linux.

Only the C# tests use a package: [xUnit](https://xunit.net), which is downloaded
the first time you build them.

### In VS Code

1. Choose **File > Open Folder** and open the `polyfit` folder itself, not `cpp`
   or `csharp`. Otherwise VS Code does not find the run configurations.
2. Install the recommended extensions when VS Code offers them: C/C++ and C#.
   You can also find them by typing `@recommended` in the Extensions view.
3. Open **Run and Debug** with **Ctrl+Shift+D**.
4. Choose what to run in the list at the top:

   | Name | What it does |
   |---|---|
   | C++ demo | Prints the errors of the QR method and draws `fit.svg` |
   | C++ tests | Runs the 12 checks of the C++ version |
   | C# demo | Prints the errors of the LU method |
   | C# tests | Runs the 18 tests of the C# version |

5. Press **F5**. VS Code builds the program and starts it in the debugger. The
   output appears in the **Terminal** panel.

"C++ demo" is selected at first, so choose "C# demo" before you press F5 if you
want the C# version. To stop at a line and look at the variables, click to the
left of its line number before you start.

To run something without the debugger, choose **Terminal > Run Task** and then
"run C++ demo", "run C++ tests", "run C# demo" or "run C# tests".

### In the terminal

C++ with CMake:

```bash
cd cpp
cmake -B build
cmake --build build
./build/demo
./build/polyfit_test
```

C++ directly with the compiler:

```bash
cd cpp
mkdir -p build
g++ -std=c++17 -Isrc examples/demo.cpp -o build/demo
./build/demo
```

C#:

```bash
cd csharp
dotnet run --project Demo
dotnet test
```

### What you should see

The C++ demo prints this:

```
Sine wave, x from 0 to 1023

degree  worst error
     1  9.5e-01
     3  2.0e-01
     5  1.6e-02
     7  6.5e-04
     9  1.6e-05
    11  2.9e-07
    13  3.6e-09
    15  3.5e-11
    17  2.3e-13

Curve of degree 3 over 26 years

x values      worst error
2000 to 2025  4.0e-08
0 to 25       1.1e-14

Wrote fit.svg
```

And the C# demo this:

```
Sine wave, x from 0 to 1023

degree  worst error
     1  9.5e-01
     3  2.0e-01
     5  1.6e-02
     7  6.5e-04
     9  1.6e-05
    11  1.6e-06
    13  1.3e-06
    15  1.2e-06
    17  1.1e-06

Curve of degree 3 over 26 years

x values      worst error
2000 to 2025  4.7e-01
0 to 25       2.6e-13
```

`4.7e-01` is short for 4.7 × 10⁻¹, which is 0.47. The smaller the error, the
better the fit.

- **Sine wave:** the values go from -1 to 1. A straight line (degree 1) misses
  the worst point by 0.95, so it is no use here. With degree 9 the error is
  only 0.000016. From degree 11 on, C# stops improving and C++ continues.
- **Curve over 26 years:** counted from 0, both versions get as close as rounding
  allows. With the years as they are, C# is off by 0.47.
- **fit.svg:** the picture at the top of this page. Only the C++ demo draws it.
  It is in `cpp/build` if you use VS Code, and in `cpp` if you use the commands
  above. Open it in a browser.

The smallest errors are rounding errors, so they can be slightly different on
your computer.

The C++ tests print one line per check. A check that does not pass is marked
`FAILED`:

```
  ok      degree 3 has 4 coefficients
  ok      coefficients of an exact polynomial are found
  ok      best line is found
  ok      degree 0 gives the mean
  ok      1 + 2x + 3x^2 at 2 is 17
  ok      no coefficients give zero
  ok      different sizes are rejected
  ok      no points are rejected
  ok      too few points are rejected
  ok      repeated x values do not count twice
  ok      degree 9 follows a sine wave closely
  ok      a curve over the years 2000 to 2025 is found

12 of 12 checks passed
```

The C# tests also check the LU decomposition itself. `dotnet test` ends with
this summary, in which only the duration changes:

```
Test run summary: Passed!
  total: 18
  failed: 0
  succeeded: 18
  skipped: 0
  duration: 713ms
```

To see the name of every test, use `dotnet test --output Detailed`. This is also
what you get in VS Code.

## Use it in your own project

- **C++:** copy the three files in `cpp/src` and include `polyfit.hpp`.
- **C#:** copy the two `.cs` files in `csharp/PolyFit`, or add a reference to
  `PolyFit.csproj`.

I develop and test it on Linux with GCC 15 and .NET 10.

## License

[MIT](LICENSE)
