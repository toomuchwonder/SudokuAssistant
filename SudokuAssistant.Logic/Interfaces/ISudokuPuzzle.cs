namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// Represents a Sudoku puzzle
    /// </summary>
    public interface ISudokuPuzzle
    {       
        /// <summary>
        /// The cells within the puzzle
        /// </summary>
        ICell[,] Cells { get; }

        /// <summary>
        /// Is the puzzle solved
        /// </summary>
        bool IsSolved { get; }

        /// <summary>
        /// Gets the cells within the puzzle
        /// </summary>
        /// <returns>A jagged array of int values. 0 indicating a unsolved cell, values 1-9 indicating solved cells</returns>
        int[][] GetCellsAsIntArray();
    }
}
