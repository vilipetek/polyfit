#pragma once

#include "matrix.hpp"

#include <cmath>
#include <stdexcept>
#include <vector>

namespace polyfit
{
    // Finds the x that minimises the length of a*x - b, for a matrix with at
    // least as many rows as columns.
    //
    // This is QR decomposition with Givens rotations. Each rotation mixes two
    // rows so that one element below the diagonal becomes zero, until only an
    // upper triangle R is left. Rotations do not change lengths, so the
    // rotated problem has the same solution as the original. Applying them to
    // b right away means that Q never has to be stored.
    inline std::vector<double> leastSquares(Matrix a, std::vector<double> b)
    {
        const std::size_t rows = a.rows();
        const std::size_t cols = a.cols();
        if (b.size() != rows || rows < cols)
        {
            throw std::invalid_argument("leastSquares: wrong matrix size");
        }

        for (std::size_t col = 0; col < cols; ++col)
        {
            for (std::size_t row = col + 1; row < rows; ++row)
            {
                if (a(row, col) == 0)
                {
                    continue;
                }

                // Rotate (a(col, col), a(row, col)) to (length, 0). hypot
                // computes the length without overflowing for large values.
                const double length = std::hypot(a(col, col), a(row, col));
                const double c = a(col, col) / length;
                const double s = a(row, col) / length;

                a(col, col) = length;
                a(row, col) = 0;
                for (std::size_t k = col + 1; k < cols; ++k)
                {
                    const double upper = a(col, k);
                    const double lower = a(row, k);
                    a(col, k) = c * upper + s * lower;
                    a(row, k) = c * lower - s * upper;
                }

                const double upper = b[col];
                const double lower = b[row];
                b[col] = c * upper + s * lower;
                b[row] = c * lower - s * upper;
            }
        }

        // Back substitution: solve R*x = b from the last row up.
        std::vector<double> x(cols);
        for (std::size_t i = cols; i-- > 0;)
        {
            if (a(i, i) == 0)
            {
                throw std::domain_error("leastSquares: no unique solution");
            }
            double sum = b[i];
            for (std::size_t k = i + 1; k < cols; ++k)
            {
                sum -= a(i, k) * x[k];
            }
            x[i] = sum / a(i, i);
        }
        return x;
    }
}
