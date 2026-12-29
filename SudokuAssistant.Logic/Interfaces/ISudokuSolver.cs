namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// An interface for solving Sudoku puzzles
    /// </summary>
    public interface ISudokuSolver
    {
        /// <summary>
        /// Solve the given puzzle
        /// </summary>
        /// <remarks>
        /// The solver may not be able to solve the puzzle because it is too hard or it may in fact be unsolvable
        /// </remarks>
        /// <param name="puzzle">The puzzle to solve</param>
        /// <returns>True if the puzzle was solved, false otherwise</returns>
        bool SolvePuzzle(ISudokuPuzzle puzzle);

        /// <summary>
        /// Hint which cell can be solved next
        /// </summary>
        /// <remarks>
        /// The solver may not be able to provide a hint because it is too hard or it may in fact be unsolvable
        /// </remarks>
        /// <param name="puzzle">The puzzle to give a hint for</param>
        /// <returns>True if a hint was given, false otherwise</returns>
        (bool hinted, ICellPosition? cellPosition) Hint(ISudokuPuzzle puzzle);
    }
}
