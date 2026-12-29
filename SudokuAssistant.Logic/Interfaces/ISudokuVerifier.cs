namespace SudokuAssistant.Logic.Interfaces
{
    /// <summary>
    /// AN interface for checking Sudoku puzzles
    /// </summary>
    public interface ISudokuVerifier
    {
        /// <summary>
        /// Verifies the puzzle, noting any cells which are problematic, e.g. where the same number exists within 2 or more groups
        /// </summary>
        /// <param name="puzzle">The puzzle to verify</param>
        /// <returns>true if the puzzle can be verified false otherise along with a container containing any cells which are problematic.</returns>
        (bool verfied, IEnumerable<ICellPosition> problemCells) VerifyPuzzle(ISudokuPuzzle puzzle);
    }
}
