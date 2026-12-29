using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Tests.Helpers
{
    public class CellGroupTestBase
    {
        protected static Cell[,] CreateCells()
        {
            Cell[,] cells = new Cell[Constants.Columns, Constants.Rows];

            for (int columnIndex = Constants.MinimumColumnIndex; columnIndex <= Constants.MaximumColumnIndex; ++columnIndex)
            {
                for (int rowIndex = Constants.MinimumRowIndex; rowIndex <= Constants.MaximumRowIndex; ++rowIndex)
                {
                    cells[columnIndex, rowIndex] = new Cell(columnIndex, rowIndex);
                }
            }

            return cells;
        }
    }
}
