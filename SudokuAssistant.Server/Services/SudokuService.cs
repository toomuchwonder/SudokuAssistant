using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;
using SudokuAssistant.Server.Models;

namespace SudokuAssistant.Server.Services
{
    public class SudokuService : ISudokuService
    {
        private readonly ISudokuSolver _sudokuSolver;
        private readonly ISudokuVerifier _sudokuVerifier;
        private readonly ISudokuPersistence _sudokuPersistence;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="sudokuSolver">An instance of the <see cref="ISudokuSolver" /> interface for solving Sudoku puzzles</param>
        /// <param name="sudokuVerifier">An instance of the <see cref="ISudokuVerifier" /> interface for verifying Sudoku puzzles</param>
        /// <param name="sudokuPersistence">An instance of the <see cref="ISudokuPersistence" /> interface for loading and saving Sudoku puzzles</param>
        /// <exception cref="ArgumentNullException">If any parameter is null</exception>
        public SudokuService(ISudokuSolver sudokuSolver, ISudokuVerifier sudokuVerifier, ISudokuPersistence sudokuPersistence)
        {
            _sudokuSolver = sudokuSolver ?? throw new ArgumentNullException(nameof(sudokuSolver));
            _sudokuVerifier = sudokuVerifier ?? throw new ArgumentNullException(nameof(sudokuVerifier));
            _sudokuPersistence = sudokuPersistence ?? throw new ArgumentNullException(nameof(sudokuPersistence));
        }

        /// <inheritdoc/>
        public (bool solved, int[][] board) Solve(int[][] board)
        {
            ISudokuPuzzle puzzle = new SudokuPuzzle(board);

            bool solved = _sudokuSolver.SolvePuzzle(puzzle);

            if (solved)
            {
                board = puzzle.GetCellsAsIntArray();
            }

            return (solved, board);
        }

        /// <inheritdoc/>
        public (bool verfied, ICellPosition[] problemCells) Check(int[][] board)
        {
            var result = _sudokuVerifier.VerifyPuzzle(new SudokuPuzzle(board));

            return (result.verfied, result.problemCells.ToArray());
        }

        /// <inheritdoc/>
        public async Task<bool> Save(int[][] board)
        {
            ISudokuPuzzle puzzle = new SudokuPuzzle(board);

            if (!puzzle.IsSolved && _sudokuVerifier.VerifyPuzzle(puzzle).verfied && _sudokuSolver.SolvePuzzle(puzzle))
            {
                return await _sudokuPersistence.SavePuzzle(new SudokuPuzzle(board));
            }

            return false;
        }

        /// <inheritdoc/>
        public async Task<(bool loaded, int[][] board)> LoadRandom(int[][] board)
        {
            ISudokuPuzzle? puzzle = await _sudokuPersistence.LoadRandomPuzzle();

            if (puzzle != null)
            {
                board = puzzle.GetCellsAsIntArray();

                return (true, board);
            }

            return (false, board);
        }

        public (bool hinted, ICellPosition? cellPosition) Hint(int[][] board)
        {
            ISudokuPuzzle puzzle = new SudokuPuzzle(board);

            return _sudokuSolver.Hint(puzzle);
        }
    }
}
