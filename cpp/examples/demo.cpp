// 1. Fits polynomials of growing degree to one period of a sine wave and
//    shows how far the worst point is off.
// 2. Fits a curve to the years 2000 to 2025, as they are and counted from 0.
// 3. Fits a noisy sine wave and draws the result to fit.svg.

#include "polyfit.hpp"

#include <algorithm>
#include <cmath>
#include <fstream>
#include <iomanip>
#include <iostream>
#include <random>
#include <string>
#include <vector>

namespace
{
    const double pi = std::acos(-1.0);

    // How far the fitted polynomial is off at the worst point.
    double worstError(const std::vector<double>& x, const std::vector<double>& y,
                      std::size_t degree)
    {
        const auto c = polyfit::fit(x, y, degree);
        double worst = 0;
        for (std::size_t i = 0; i < x.size(); ++i)
        {
            worst = std::max(worst, std::abs(polyfit::evaluate(c, x[i]) - y[i]));
        }
        return worst;
    }

    void printAccuracy()
    {
        std::vector<double> x, y;
        for (int i = 0; i < 1024; ++i)
        {
            x.push_back(i);
            y.push_back(std::sin(i / 1024.0 * 2 * pi));
        }

        std::cout << "Sine wave, x from 0 to 1023\n\ndegree  worst error\n";
        for (std::size_t degree = 1; degree <= 17; degree += 2)
        {
            std::cout << std::setw(6) << degree << "  " << std::scientific
                      << std::setprecision(1) << worstError(x, y, degree) << '\n';
        }
    }

    // The points are exactly on a curve of degree 3, so the error should be 0.
    void printYears()
    {
        std::vector<double> years, sinceStart, y;
        for (int t = 0; t <= 25; ++t)
        {
            years.push_back(2000 + t);
            sinceStart.push_back(t);
            y.push_back(10 + 2 * t - 0.1 * t * t + 0.003 * t * t * t);
        }

        std::cout << "\nCurve of degree 3 over 26 years\n\nx values      worst error\n"
                  << std::scientific << std::setprecision(1)
                  << "2000 to 2025  " << worstError(years, y, 3) << '\n'
                  << "0 to 25       " << worstError(sinceStart, y, 3) << '\n';
    }

    void drawFit(const std::string& filename)
    {
        const int count = 128;
        const std::size_t degree = 7;

        std::mt19937 random(2013); // fixed seed: the same picture every time
        std::uniform_real_distribution<double> noise(-0.5, 0.5);
        std::vector<double> x, y;
        for (int i = 0; i < count; ++i)
        {
            x.push_back(i);
            y.push_back(std::sin(i / double(count) * 2 * pi) + noise(random));
        }
        const auto c = polyfit::fit(x, y, degree);

        // The plot area is 640 x 300 pixels at (50, 60), y from -1.5 to 1.5.
        const auto px = [&](double v) { return 50 + v / (count - 1) * 640; };
        const auto py = [](double v) { return 210 - v * 100; };

        std::ofstream svg(filename);
        svg << std::fixed << std::setprecision(1)
            << "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 720 400'"
               " font-family='sans-serif' font-size='13' fill='#666666'>\n"
               "<rect width='720' height='400' fill='#ffffff'/>\n"
               "<text x='50' y='24' font-size='16' fill='#191919'>"
               "Noisy sine wave and its degree " << degree << " fit</text>\n"
               "<circle cx='55' cy='42' r='4' fill='#257de0'/>"
               "<text x='66' y='46'>Data</text>\n"
               "<path d='M112 42h18' stroke='#f47230' stroke-width='2'/>"
               "<text x='136' y='46'>Fitted polynomial</text>\n";

        for (int v = -1; v <= 1; ++v)
        {
            svg << "<path d='M50 " << py(v) << "h640' stroke='#e5e5e5'/>"
                << "<text x='40' y='" << py(v) + 4 << "' text-anchor='end'>" << v << "</text>\n";
        }
        for (int v = 0; v < count; v += 32)
        {
            svg << "<text x='" << px(v) << "' y='384' text-anchor='middle'>" << v << "</text>\n";
        }
        for (int i = 0; i < count; ++i)
        {
            svg << "<circle cx='" << px(x[i]) << "' cy='" << py(y[i])
                << "' r='4' fill='#257de0' stroke='#ffffff'/>\n";
        }

        svg << "<polyline fill='none' stroke='#f47230' stroke-width='2'"
               " stroke-linejoin='round' points='";
        for (int i = 0; i < count; ++i)
        {
            svg << px(i) << ',' << py(polyfit::evaluate(c, i)) << ' ';
        }
        svg << "'/>\n</svg>\n";
    }
}

int main()
{
    printAccuracy();
    printYears();
    drawFit("fit.svg");
    std::cout << "\nWrote fit.svg\n";
}
