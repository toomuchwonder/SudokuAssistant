namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// Represents the position of a cell in the Sudoku grid
    /// </summary>
    public interface ICellPosition
    {
        /// <summary>
        /// The column index of the cell in the Sudoku grid
        /// </summary>
        int Column { get; }

        /// <summary>
        /// The row index of the cell in the Sudoku grid
        /// </summary>
        int Row { get; }
    }
}
