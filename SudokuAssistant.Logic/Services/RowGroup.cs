using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Represents a row of cells
    /// </summary>
    public class RowGroup : RectangularCellGroup
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="rowIndex">The index of the row.</param>
        public RowGroup(int rowIndex) : base(Constants.MinimumColumnIndex, Constants.MaximumColumnIndex, rowIndex, rowIndex) { }
    }
}
