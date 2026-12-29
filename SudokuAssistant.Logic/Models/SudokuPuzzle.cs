using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SQLitePCL;
using SudokuAssistant.Logic.Interfaces;

namespace SudokuAssistant.Logic.Models
{
    /// <summary>
    /// Represents a Sudoku puzzle
    /// </summary>
    public class SudokuPuzzle : ISudokuPuzzle
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public SudokuPuzzle()
        {
            Cells = CreateCells();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="cells">The cells for the puzzle.</param>
        public SudokuPuzzle(ICell[,] cells)
        {
            Cells = cells;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="cells">The cells for the puzzle.</param>
        public SudokuPuzzle(int[][] cells) : this(CreateCells(cells))
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="cells">The cells for the puzzle.</param>
        public SudokuPuzzle(int[,] cells) : this(CreateCells(cells))
        {          
        }

        /// <inheritdoc/>
        public ICell[,] Cells { get; }


        private static Cell[,] CreateCells(int[][] board)
        {
            int rows = board.Length;
            int cols = board[0].Length;

            Cell[,] cells = CreateCells();

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < cols; column++)
                {
                    int value = board[row][column];

                    if (value != 0)
                    {
                        cells[column, row].Value = value;
                    }
                }
            }

            return cells;
        }

        protected static Cell[,] CreateCells(int[,] intArray)
        {
            int rows = intArray.GetLength(0);
            int columns = intArray.GetLength(1);

            Cell[,] cells = CreateCells();

            for (int rowIndex = 0; rowIndex < rows; ++rowIndex)
            {
                for (int columnIndex = 0; columnIndex < columns; ++columnIndex)
                {
                    cells[columnIndex, rowIndex] = new Cell(columnIndex, rowIndex);

                    int cellValue = intArray[rowIndex, columnIndex];
                    if (cellValue != 0)
                    {
                        cells[columnIndex, rowIndex].Value = cellValue;
                    }
                }
            }

            return cells;
        }

        private static Cell[,] CreateCells()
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

        ///  <inheritdoc/>
        public int[][] GetCellsAsIntArray()
        {
            int[][] intArray = new int[Constants.Rows][];

            for (int index = 0; index < Constants.Rows; index++)
            {
                intArray[index] = new int[Constants.Columns];
            }

            for (int columnIndex = Constants.MinimumColumnIndex; columnIndex <= Constants.MaximumColumnIndex; ++columnIndex)
            {
                for (int rowIndex = Constants.MinimumRowIndex; rowIndex <= Constants.MaximumRowIndex; ++rowIndex)
                {
                    ICell cell = Cells[columnIndex, rowIndex];

                    if (cell.IsSolved)
                    {
                        intArray[rowIndex][columnIndex] = cell.Value;
                    }
                    else
                    {
                        intArray[rowIndex][columnIndex] = 0;
                    }
                }
            }

            return intArray;
        }

        /// <inheritdoc/>
        public bool IsSolved
        {
            get
            {
                for (int columnIndex = 0; columnIndex < 9; ++columnIndex)
                {
                    for (int rowIndex = 0; rowIndex < 9; ++rowIndex)
                    {
                        ICell currentCell = Cells[columnIndex, rowIndex];

                        if (!currentCell.IsSolved)
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }
    }
}
