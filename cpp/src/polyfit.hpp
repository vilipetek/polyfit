#pragma once

#include "givens.hpp"
#include "matrix.hpp"

#include <set>
#include <stdexcept>
#include <vector>

namespace polyfit
{
    // Finds the polynomial of the given degree that is closest to the points
    // (x[i], y[i]) in the least squares sense.
    //
    // Returns degree + 1 coefficients, starting with the constant:
    // y = c[0] + c[1]*x + c[2]*x^2 + ...
    //
    // Throws std::invalid_argument if x and y differ in size, or if there are
    // not enough different x values to determine the polynomial.
    inline std::vector<double> fit(const std::vector<double>& x,
                                   const std::vector<double>& y,
                                   std::size_t degree)
    {
        if (x.size() != y.size())
        {
            throw std::invalid_argument("fit: x and y differ in size");
        }
        if (std::set<double>(x.begin(), x.end()).size() <= degree)
        {
            throw std::invalid_argument("fit: not enough different x values");
        }

        // One row per point: 1, x, x^2, ...
        Matrix powers(x.size(), degree + 1);
        for (std::size_t row = 0; row < x.size(); ++row)
        {
            double value = 1;
            for (std::size_t col = 0; col <= degree; ++col)
            {
                powers(row, col) = value;
                value *= x[row];
            }
        }

        return leastSquares(powers, y);
    }

    // Value of the polynomial at x, computed with Horner's method.
    inline double evaluate(const std::vector<double>& coefficients, double x)
    {
        double result = 0;
        for (std::size_t i = coefficients.size(); i-- > 0;)
        {
            result = result * x + coefficients[i];
        }
        return result;
    }
}
