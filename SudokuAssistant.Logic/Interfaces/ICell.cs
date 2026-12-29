namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// Represents a cell within a Sudoku Puzzle
    /// </summary>
    public interface ICell
    {
        /// <summary>
        /// Gets the column index of the cell
        /// </summary>
        int ColumnIndex { get; }

        /// <summary>
        /// Gets the row index of the cell
        /// </summary>
        int RowIndex { get; }

        /// <summary>
        /// Gets a set of values that the cell may contain
        /// </summary>
        /// <remarks>
        /// Values will be removed from the collection as other cells within common groups are solved
        /// </remarks>
        SortedSet<int> PossibleValues { get; }

        /// <summary>
        /// Whether this cell is solved.
        /// </summary>
        bool IsSolved => (PossibleValues.Count == 1);

        /// <summary>
        /// The value that this cell contains if it is solved
        /// </summary>
        int Value { get; set; }

        /// <summary>
        /// Removes a possible value from this cell if it is confirmed solved elsewhere or if thic cell is confirmed to contain that value
        /// </summary>
        /// <param name="value">The value to remove from the possible values</param>
        void RemovePossibleValue(int value);
    }
}
