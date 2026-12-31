namespace PolyFit;

/// <summary>
/// Splits a square matrix into a lower and an upper triangle, which makes
/// linear equations with that matrix easy to solve.
/// </summary>
public sealed class LuDecomposition
{
    private readonly int _size;

    // Both triangles share one matrix. The diagonal of L is always 1, so only
    // the diagonal of U is stored.
    private readonly double[,] _lu;

    // _rowOrder[i] is the original index of the row that is now in place i.
    private readonly int[] _rowOrder;

    /// <exception cref="ArgumentException">
    /// The matrix is not square, or it is singular.
    /// </exception>
    public LuDecomposition(double[,] matrix)
    {
        _size = matrix.GetLength(0);
        if (matrix.GetLength(1) != _size)
        {
            throw new ArgumentException("Matrix is not square", nameof(matrix));
        }

        _lu = (double[,])matrix.Clone();
        _rowOrder = Enumerable.Range(0, _size).ToArray();

        for (int col = 0; col < _size; col++)
        {
            // Dividing by a small number magnifies rounding errors, so use the
            // row with the largest value in this column.
            int pivot = col;
            for (int row = col + 1; row < _size; row++)
            {
                if (Math.Abs(_lu[row, col]) > Math.Abs(_lu[pivot, col]))
                {
                    pivot = row;
                }
            }
            if (_lu[pivot, col] == 0)
            {
                throw new ArgumentException("Matrix is singular", nameof(matrix));
            }
            SwapRows(col, pivot);

            for (int row = col + 1; row < _size; row++)
            {
                double factor = _lu[row, col] / _lu[col, col];
                _lu[row, col] = factor;
                for (int k = col + 1; k < _size; k++)
                {
                    _lu[row, k] -= factor * _lu[col, k];
                }
            }
        }
    }

    /// <summary>Finds the x for which matrix * x = b.</summary>
    public double[] Solve(double[] b)
    {
        if (b.Length != _size)
        {
            throw new ArgumentException("Wrong number of values", nameof(b));
        }

        // Solve L * y = b from the top down.
        var x = new double[_size];
        for (int row = 0; row < _size; row++)
        {
            x[row] = b[_rowOrder[row]];
            for (int k = 0; k < row; k++)
            {
                x[row] -= _lu[row, k] * x[k];
            }
        }

        // Solve U * x = y from the bottom up.
        for (int row = _size - 1; row >= 0; row--)
        {
            for (int k = row + 1; k < _size; k++)
            {
                x[row] -= _lu[row, k] * x[k];
            }
            x[row] /= _lu[row, row];
        }
        return x;
    }

    private void SwapRows(int a, int b)
    {
        if (a == b)
        {
            return;
        }
        for (int k = 0; k < _size; k++)
        {
            (_lu[a, k], _lu[b, k]) = (_lu[b, k], _lu[a, k]);
        }
        (_rowOrder[a], _rowOrder[b]) = (_rowOrder[b], _rowOrder[a]);
    }
}
