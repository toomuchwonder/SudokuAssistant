using Microsoft.EntityFrameworkCore;
using SudokuAssistant.Data.Models;
using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Loads and saves puzzles
    /// </summary>
    public class SudokuPersistence : ISudokuPersistence
    {
        private readonly SudokuDbContext _dbContext;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">The database context</param>
        public SudokuPersistence(SudokuDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<ISudokuPuzzle?> LoadRandomPuzzle()
        {
            var count = await _dbContext.SudokuPuzzles.CountAsync();

            if (count > 0)
            {
                var randomIndex = Random.Shared.Next(0, count);

                PuzzleData? loadedRandomPuzzle = await _dbContext.SudokuPuzzles.Include(p => p.CellData).OrderBy(p => p.Id).Skip(randomIndex).FirstOrDefaultAsync();

                if (loadedRandomPuzzle != null)
                {
                    ISudokuPuzzle puzzle = new SudokuPuzzle();

                    foreach (var cell in loadedRandomPuzzle.CellData)
                    {
                        if (cell.Value != 0)
                        {
                            puzzle.Cells[cell.ColumnIndex, cell.RowIndex].Value = cell.Value;
                        }
                    }

                    return puzzle;
                }
            }

            return null;
        }

        /// <inheritdoc/>
        public async Task<bool> SavePuzzle(ISudokuPuzzle puzzle)
        {
            try
            { 
                PuzzleData data = PuzzleDataFromPuzzle(puzzle);

                var exists = await _dbContext.SudokuPuzzles.AnyAsync(p => p.Signature == data.Signature);

                if (exists)
                {
                    return false;
                }

                _dbContext.SudokuPuzzles.Add(data);

                return (await _dbContext.SaveChangesAsync() != 0);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
            }

            return false;
        }

        private static PuzzleData PuzzleDataFromPuzzle(ISudokuPuzzle puzzle)
        {
            ICollection<CellData> data = puzzle.Cells.Cast<ICell>().Select(c => CellDataFromCell(c)).ToList();

            string signature = CreateSignature(data);

            return new PuzzleData() { CellData = data, Signature = signature };
        }
        
        private static CellData CellDataFromCell(ICell cell)
        {
            return new CellData(cell.ColumnIndex, cell.RowIndex, cell.IsSolved ? cell.Value : 0);
        }

        private static string CreateSignature(IEnumerable<CellData> cells)
        {
            return string.Join(";", cells.OrderBy(c => c.RowIndex).ThenBy(c => c.ColumnIndex).Select(c => $"{c.RowIndex},{c.ColumnIndex},{c.Value}"));
        }
    }
}
