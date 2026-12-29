using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SudokuAssistant.Data.Models
{
    /// <summary>
    /// Represents a Sudoku cell
    /// </summary>
    /// <remarks>
    /// For persistence
    /// </remarks>
    public class CellData
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="columnIndex">The column index of the cell</param>
        /// <param name="rowIndex">The row index of the cell</param>
        /// <param name="value">The value the cell contains</param>
        public CellData (int columnIndex, int rowIndex, int value)
        {
            ColumnIndex = columnIndex;
            RowIndex = rowIndex;
            Value = value;
        }

        /// <summary>
        /// The unique id of the cell
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// The column index of the cell
        /// </summary>
        public int ColumnIndex { get; set; }

        /// <summary>
        /// The row index of the cell
        /// </summary>
        public int RowIndex { get; set; }

        /// <summary>
        /// The value the cell contains
        /// </summary>
        public int Value { get; set; }
    }
}
