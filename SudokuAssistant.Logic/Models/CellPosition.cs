using SudokuAssistant.Logic.Interfaces;

namespace SudokuAssistant.Logic.Models
{
    /// <summary>
    /// Represents the position of a cell in the Sudoku grid
    /// </summary>
    public struct CellPosition : ICellPosition
    {
        /// <inheritdoc/>
        public int Column { get; set; }
        /// <inheritdoc/>
        public int Row { get; set; }
    }
}
