// Plain test program without a framework. Prints every check and returns
// non-zero if one fails.

#include "polyfit.hpp"

#include <algorithm>
#include <cmath>
#include <iostream>
#include <string>

namespace
{
    int checks = 0;
    int failures = 0;

    void check(bool ok, const std::string& what)
    {
        std::cout << (ok ? "  ok      " : "  FAILED  ") << what << '\n';
        ++checks;
        if (!ok)
        {
            ++failures;
        }
    }

    bool near(double a, double b, double tolerance)
    {
        return std::abs(a - b) <= tolerance;
    }

    template <typename Function>
    bool throwsInvalidArgument(Function function)
    {
        try
        {
            function();
        }
        catch (const std::invalid_argument&)
        {
            return true;
        }
        return false;
    }

    void testExactPolynomial()
    {
        // Points on y = 3 - 2x + 0.5x^3 must give those coefficients back.
        std::vector<double> x, y;
        for (int i = -5; i <= 5; ++i)
        {
            x.push_back(i);
            y.push_back(3 - 2.0 * i + 0.5 * i * i * i);
        }
        const auto c = polyfit::fit(x, y, 3);
        check(c.size() == 4, "degree 3 has 4 coefficients");
        check(near(c[0], 3, 1e-10) && near(c[1], -2, 1e-10) &&
              near(c[2], 0, 1e-10) && near(c[3], 0.5, 1e-10),
              "coefficients of an exact polynomial are found");
    }

    void testLeastSquares()
    {
        // Worked by hand: the best line through (0,0), (1,2), (2,1) is
        // y = 0.5 + 0.5x.
        const auto c = polyfit::fit({0, 1, 2}, {0, 2, 1}, 1);
        check(near(c[0], 0.5, 1e-12) && near(c[1], 0.5, 1e-12), "best line is found");
    }

    void testConstant()
    {
        const auto c = polyfit::fit({7, 7, 7}, {1, 2, 6}, 0);
        check(c.size() == 1 && near(c[0], 3, 1e-12), "degree 0 gives the mean");
    }

    void testEvaluate()
    {
        check(polyfit::evaluate({1, 2, 3}, 2) == 17, "1 + 2x + 3x^2 at 2 is 17");
        check(polyfit::evaluate({}, 2) == 0, "no coefficients give zero");
    }

    void testInvalidInput()
    {
        check(throwsInvalidArgument([] { polyfit::fit({1, 2}, {1}, 1); }),
              "different sizes are rejected");
        check(throwsInvalidArgument([] { polyfit::fit({}, {}, 0); }),
              "no points are rejected");
        check(throwsInvalidArgument([] { polyfit::fit({1, 2}, {1, 2}, 2); }),
              "too few points are rejected");
        check(throwsInvalidArgument([] { polyfit::fit({1, 1, 2}, {1, 2, 3}, 2); }),
              "repeated x values do not count twice");
    }

    void testSineWave()
    {
        // The powers of x reach 1e27 here, which is hard on the arithmetic.
        std::vector<double> x, y;
        for (int i = 0; i < 1024; ++i)
        {
            x.push_back(i);
            y.push_back(std::sin(i / 1024.0 * 2 * std::acos(-1.0)));
        }
        const auto c = polyfit::fit(x, y, 9);
        double worst = 0;
        for (std::size_t i = 0; i < x.size(); ++i)
        {
            worst = std::max(worst, std::abs(polyfit::evaluate(c, x[i]) - y[i]));
        }
        check(worst < 1e-4, "degree 9 follows a sine wave closely");
    }

    void testYears()
    {
        // Large x values that are close together are hard to tell apart.
        std::vector<double> x, y;
        for (int t = 0; t <= 25; ++t)
        {
            x.push_back(2000 + t);
            y.push_back(10 + 2 * t - 0.1 * t * t + 0.003 * t * t * t);
        }
        const auto c = polyfit::fit(x, y, 3);
        double worst = 0;
        for (std::size_t i = 0; i < x.size(); ++i)
        {
            worst = std::max(worst, std::abs(polyfit::evaluate(c, x[i]) - y[i]));
        }
        check(worst < 1e-5, "a curve over the years 2000 to 2025 is found");
    }
}

int main()
{
    testExactPolynomial();
    testLeastSquares();
    testConstant();
    testEvaluate();
    testInvalidInput();
    testSineWave();
    testYears();

    std::cout << '\n' << checks - failures << " of " << checks << " checks passed\n";
    return failures ? 1 : 0;
}
