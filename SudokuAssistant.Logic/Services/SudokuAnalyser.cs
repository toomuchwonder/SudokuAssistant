using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Base class for analysing a Sudoku puzzle
    /// </summary>
    public class SudokuAnalyser
    {
        /// <summary>
        /// Constructor
        /// </summary>
        protected SudokuAnalyser()
        {
            CellGroups = CreateCellGroups();
        }

        /// <summary>
        /// The groups of cells within the puzzle
        /// </summary>
        protected IReadOnlyList<ICellGroup> CellGroups { get; }

        private static IReadOnlyList<ICellGroup> CreateCellGroups()
        {
            List<ICellGroup> cellGroups = new List<ICellGroup>();

            for (int columnIndex = Constants.MinimumColumnIndex; columnIndex <= Constants.MaximumColumnIndex; ++columnIndex)
            {
                cellGroups.Add(new ColumnGroup(columnIndex));
            }
            for (int rowIndex = Constants.MinimumRowIndex; rowIndex <= Constants.MaximumRowIndex; ++rowIndex)
            {
                cellGroups.Add(new RowGroup(rowIndex));
            }
            for (int squareColumnIndex = 0; squareColumnIndex < (Constants.Columns / Constants.SquareSize); ++squareColumnIndex)
            {
                for (int squareRowIndex = 0; squareRowIndex < (Constants.Rows / Constants.SquareSize); ++squareRowIndex)
                {
                    cellGroups.Add(new SquareGroup(squareColumnIndex, squareRowIndex));
                }
            }

            return cellGroups;
        }
    }
}
