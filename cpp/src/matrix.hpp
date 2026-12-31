#pragma once

#include <cstddef>
#include <vector>

namespace polyfit
{
    // A minimal dense matrix, stored row by row in one block of memory.
    class Matrix
    {
    public:
        Matrix(std::size_t rows, std::size_t cols)
            : rows_(rows), cols_(cols), data_(rows * cols)
        {
        }

        double& operator()(std::size_t row, std::size_t col)
        {
            return data_[row * cols_ + col];
        }

        double operator()(std::size_t row, std::size_t col) const
        {
            return data_[row * cols_ + col];
        }

        std::size_t rows() const { return rows_; }
        std::size_t cols() const { return cols_; }

    private:
        std::size_t rows_;
        std::size_t cols_;
        std::vector<double> data_;
    };
}
