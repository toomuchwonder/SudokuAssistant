using SudokuAssistant.Logic.Interfaces;

namespace SudokuAssistant.Server.Services
{
    public interface ISudokuService
    {
        /// <summary>
        /// Solves a sudoku puzzle 
        /// </summary>
        /// <param name="board">The unsolved board, this will contain the result upon solving</param>
        /// <returns>true if the puzzle was solved, false otherwise</returns>
        (bool solved, int[][] board) Solve(int[][] board);

        /// <summary>
        /// Check a sudoku puzzle 
        /// </summary>
        /// <param name="board">The board to check</param>
        /// <returns>true if the puzzle was verified, false otherwise</returns>
        (bool verfied, ICellPosition[] problemCells) Check(int[][] board);

        /// <summary>
        /// Loads a random puzzle from the database
        /// </summary>
        /// <param name="board">The board to populate</param>
        /// <returns>true if the puzzle was loaded, false otherwise</returns>
        Task<(bool loaded, int[][] board)> LoadRandom(int[][] board);

        /// <summary>
        /// Saves a sudoku puzzle 
        /// </summary>
        /// <param name="board">The board to save</param>
        /// <returns>true if the puzzle was saved, false otherwise</returns>
        Task<bool> Save(int[][] board);

        /// <summary>
        /// Hint which cell can be solved next
        /// </summary>
        /// <remarks>
        /// The solver may not be able to provide a hint because it is too hard or it may in fact be unsolvable
        /// </remarks>
        /// <param name="puzzle">The puzzle to give a hint for</param>
        /// <returns>True if a hint was given, false otherwise</returns>
        (bool hinted, ICellPosition? cellPosition) Hint(int[][] board);
    }
}
