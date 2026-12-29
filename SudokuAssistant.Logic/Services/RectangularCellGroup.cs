using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Represents a rectangular group of cells within the Sudoku puzzle.
    /// </summary>
    public class RectangularCellGroup : ICellGroup
    {
        private int _startColumn;
        private int _endColumn;
        private int _startRow;
        private int _endRow;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="startColumn">The start column index.</param>
        /// <param name="endColumn">The end column index.</param>
        /// <param name="startRow">The start row index.</param>
        /// <param name="endRow">The end row index.</param>
        /// <exception cref="InvalidDataException">
        /// If the group dimensions are invalid, 
        /// i.e. if any index is not valid (e.g. < 1 or > 9),
        /// if the start index is greater than the end index, 
        /// or if the cell count is not 9.
        /// </exception>
        public RectangularCellGroup(int startColumn, int endColumn, int startRow, int endRow)
        { 
            _startColumn = ((startColumn >= Constants.MinimumColumnIndex) && (startColumn <= Constants.MaximumColumnIndex)) ? startColumn : throw new InvalidDataException(nameof(startColumn));
            _endColumn = ((endColumn >= Constants.MinimumColumnIndex) && (endColumn <= Constants.MaximumColumnIndex) && (startColumn <= endColumn))  ? endColumn : throw new InvalidDataException(nameof(endColumn));
            _startRow = ((startRow >= Constants.MinimumRowIndex) && (startRow <= Constants.MaximumRowIndex)) ? startRow : throw new InvalidDataException(nameof(startRow));
            _endRow = ((endRow >= Constants.MinimumRowIndex) && (endRow <= Constants.MaximumRowIndex) && (startRow <= endRow)) ? endRow : throw new InvalidDataException(nameof(endRow));

            if ((((_endColumn - _startColumn) + 1) * ((_endRow - _startRow) + 1)) != 9)
            {
                throw new InvalidDataException(Resource.GroupIncorrectCellCount);
            }
        }

        /// <inheritdoc>/
        public ICell[] GetIncludedCells(ICell[,] allCells)
        {
            List<ICell> includedCells =[];

            for (int columnIndex = _startColumn; columnIndex <= _endColumn; ++columnIndex)
            {
                for (int rowIndex = _startRow; rowIndex <= _endRow; ++rowIndex)
                {
                    includedCells.Add(allCells[columnIndex, rowIndex]);
                }
            }

            return includedCells.ToArray();
        }

        /// <inheritdoc>/
        public bool ContainsCell(ICell cell)
        {
            return ContainsCell(cell.ColumnIndex, cell.RowIndex);
        }

        /// <inheritdoc>/
        private bool ContainsCell(int column, int row)
        {
            return column >= _startColumn && column <= _endColumn
                && row >= _startRow && row <= _endRow;
        }
    }
}
