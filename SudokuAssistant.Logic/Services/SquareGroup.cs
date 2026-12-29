using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Represents a 3x3 square of cells
    /// </summary>
    public class SquareGroup : RectangularCellGroup
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="columnIndex">The index of the column. Note: This is the square index, not the cell index.</param>
        /// <param name="rowIndex">The index of the row. Note: This is the square index, not the cell index.</param>
        public SquareGroup(int columnIndex, int rowIndex) : base(columnIndex * Constants.SquareSize, 
                                                                (columnIndex * Constants.SquareSize) + (Constants.SquareSize - 1), 
                                                                rowIndex * Constants.SquareSize, 
                                                                (rowIndex * Constants.SquareSize) + (Constants.SquareSize - 1)) 
        { 
        }
    }
}
