using Microsoft.EntityFrameworkCore;

namespace SudokuAssistant.Data.Models
{
    /// <summary>
    /// Provides persistence for Sudoku puzzles
    /// </summary>
    public class SudokuDbContext : DbContext
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="options">The options for this context.</param>
        public SudokuDbContext(DbContextOptions<SudokuDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// This creates a "SudokuPuzzles" table in your database
        /// </summary>
        public DbSet<PuzzleData> SudokuPuzzles { get; set; }
    }
}
