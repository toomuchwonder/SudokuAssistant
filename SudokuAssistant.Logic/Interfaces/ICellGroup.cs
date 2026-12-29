namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// Represents one of the groups on the Sudoku board
    /// </summary>
    public interface ICellGroup
    {
        /// <summary>
        /// Filters the provided cells returning only those included in the group
        /// </summary>
        /// <param name="allCells">All of the cells on the Sudoku board</param>
        /// <returns>A collection containing the cells included in the group</returns>
        ICell[] GetIncludedCells(ICell[,] allCells);

        /// <summary>
        /// Checks whether the given cell is included in the group
        /// </summary>
        /// <param name="cell">The cell to check</param>
        /// <returns>true if the cell is included in the group, false otherwise.</returns>
        bool ContainsCell(ICell cell);
    }
}
