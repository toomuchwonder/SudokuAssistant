using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SudokuAssistant.Data.Models
{
    [Index(nameof(Signature), IsUnique = true)]

    /// <summary>
    /// Represents a Sudoku puzzle
    /// </summary>
    public class PuzzleData
    {
        /// <summary>
        /// The unique id of the puzzle
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int Id { get; set; }
        
        /// <summary>
        /// The cells that make up the puzzle
        /// </summary>
        public ICollection<CellData> CellData { get; set; } = [];

        /// <summary>
        /// A signature generated from the cell data of the puzzle
        /// </summary>
        /// <remarks>
        /// Provided so that entity framework can tell if the puzzle has already been persisted
        /// </remarks>
        [MaxLength(512)]
        public string Signature { get; set; } = "";
    }
}
