namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// Allows Sudoku puzzles to be loaded and saved
    /// </summary>
    public interface ISudokuPersistence
    {
        /// <summary>
        /// Saves the given puzzle
        /// </summary>
        /// <param name="puzzle">The puzzle to be saved</param>
        /// <returns>true if the puzzle was saved, false otherwise</returns>
        Task<bool> SavePuzzle(ISudokuPuzzle puzzle);

        /// <summary>
        /// Loads a random puzzle
        /// </summary>
        /// <returns>A random puzzle stored in the database.</returns>
        Task<ISudokuPuzzle?> LoadRandomPuzzle();
    }
}
