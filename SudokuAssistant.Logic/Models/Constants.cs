namespace SudokuAssistant.Logic.Models
{
    /// <summary>
    /// Contains constants related to Sudoku puzzles
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// The minimum value allowed in a Sudkoku cell
        /// </summary>
        public const int MinimumValue = 1;
        /// <summary>
        /// The maximum value allowed in a Sudoku cell
        /// </summary>
        public const int MaximumValue = 9;

        /// <summary>
        /// All of the numbers within the Sudoku grid
        /// </summary>
        public static readonly IReadOnlyList<int> AllNumbers = [1, 2, 3, 4, 5, 6, 7, 8, 9];

        /// <summary>
        /// The number of columns
        /// </summary>
        public const int Columns = 9;
        /// <summary>
        ///  The first column index
        /// </summary>
        public const int MinimumColumnIndex = 0;
        /// <summary>
        /// The final column index
        /// </summary>
        public const int MaximumColumnIndex = MinimumColumnIndex + (Columns - 1);

        /// <summary>
        /// The number of rows
        /// </summary>
        public const int Rows = 9;
        /// <summary>
        /// The first row index
        /// </summary>
        public const int MinimumRowIndex = 0;
        /// <summary>
        /// The final row index
        /// </summary>
        public const int MaximumRowIndex = MinimumRowIndex + (Rows - 1);

        /// <summary>
        /// The height and width of a sqaure group within a Sudoku grid.
        /// </summary>
        public const int SquareSize = 3;
    }
}
