using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Represents a column within the Sudoku puzzle.
    /// </summary>
    public class ColumnGroup : RectangularCellGroup
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="columnIndex">The index of the column</param>
        public ColumnGroup(int columnIndex) : base(columnIndex, columnIndex, Constants.MinimumRowIndex, Constants.MaximumRowIndex) { }
    }
}
