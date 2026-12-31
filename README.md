# polyfit

Fits a polynomial to data points, like `polyfit` in MATLAB. There is a C++17
version and a C# version, both small, written from scratch and without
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

## Two versions, two methods

Both find the least squares solution, but in different ways:

- **C++** applies QR decomposition with Givens rotations directly to the data.
- **C#** builds the normal equations and solves them with LU decomposition.

LU needs less memory, because it never stores a row per data point. QR is more
accurate. This is the worst error when fitting one period of a sine wave,
sampled at x = 0 to 1023:

| Degree | LU (C#) | QR (C++) |
|---:|---:|---:|
| 5 | 1.6e-02 | 1.6e-02 |
| 9 | 1.6e-05 | 1.6e-05 |
| 11 | 1.6e-06 | 2.9e-07 |
| 13 | 1.3e-06 | 3.6e-09 |
| 17 | 1.1e-06 | 2.3e-13 |

![Worst error by polynomial degree for both methods](docs/accuracy.svg)

Up to degree 9, both are equally good here. That changes when the x values are
large and close together, like years. This is the worst error for a curve of
degree 3 over the years 2000 to 2025, with values up to 44:

| x values | LU (C#) | QR (C++) |
|---|---:|---:|
| 2000 to 2025 | 4.7e-01 | 4.0e-08 |
| 0 to 25 | 2.6e-13 | 1.1e-14 |

The C# version gives no warning when this happens. Count the years from 0 and
the problem is gone.

The demos print all of these numbers, as shown in
[What you should see](#what-you-should-see). The differences come from the
method and not from the language.

## Build and run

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

## What you should see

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
- **Curve over 26 years:** the points lie exactly on a curve of degree 3, so the
  error should be 0. Counted from 0, both versions get as close as rounding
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

## Good to know

- You need more different x values than the degree. Otherwise many polynomials
  fit equally well, and both versions report an error.
- A high degree follows the noise instead of the data. Start low.
- If your x values are years, timestamps or other large numbers, subtract the
  first one from all of them. Do the same with every x you evaluate later.
- If you do need a high degree, scale x to the range -1 to 1. Large x values
  raised to high powers cause rounding errors.
- Remove missing values (NaN) and infinity from the data first. The input is not
  checked for them, and they usually turn every coefficient into NaN.

Developed and tested on Linux with GCC 15 and .NET 10.

## History

The C++ version was first written in 2013 and the C# version in 2014. Both were
updated in 2026.

## License

[MIT](LICENSE)
